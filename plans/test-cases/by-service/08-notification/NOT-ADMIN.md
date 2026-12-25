# NOT-ADMIN — Quản trị Push Status, Broadcast đa kênh & Quản lý lịch gửi định kỳ (Admin)

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** `GET /api/notifications/admin/push-status`, `POST /api/notifications/admin/broadcast`, `GET /api/notifications/admin/schedules`, `POST /api/notifications/admin/schedules`, `PATCH /api/notifications/admin/schedules/{scheduleId:int}/toggle`, `POST /api/notifications/admin/schedules/{scheduleId:int}/run-now`, `DELETE /api/notifications/admin/schedules/{scheduleId:int}`
- **Mã nguồn đối chiếu:** `services/notification/Controllers/NotificationsController.cs`, `services/notification/Services/NotificationApplicationService.cs`, `services/notification/Models/NotificationRecord.cs`
- **Fixture chuẩn:** RBAC `[Authorize(Roles = "ADMIN")]`; tập `NotificationRecipients` phân tầng `ALL | VIP | FREE` kết hợp `NotificationDeviceTokens`; bộ lọc URL an toàn `NormalizeTargetUrl` (`/...` không phải `//...`, hoặc `https://...`).
- **Tổng số test case:** **260** (`Critical`: 72 · `Major`: 120 · `Minor`: 68)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-ADMIN-0001` | GET /api/notifications/admin/push-status — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0001] | Critical | Untested |
| 2 | `NOT-ADMIN-0002` | GET /api/notifications/admin/push-status — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0002] | Critical | Untested |
| 3 | `NOT-ADMIN-0003` | GET /api/notifications/admin/push-status — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0003] | Critical | Untested |
| 4 | `NOT-ADMIN-0004` | GET /api/notifications/admin/push-status — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0004] | Major | Untested |
| 5 | `NOT-ADMIN-0005` | GET /api/notifications/admin/push-status — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0005] | Critical | Untested |
| 6 | `NOT-ADMIN-0006` | GET /api/notifications/admin/push-status — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0006] | Critical | Untested |
| 7 | `NOT-ADMIN-0007` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0007] | Critical | Untested |
| 8 | `NOT-ADMIN-0008` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0008] | Critical | Untested |
| 9 | `NOT-ADMIN-0009` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0009] | Critical | Untested |
| 10 | `NOT-ADMIN-0010` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0010] | Major | Untested |
| 11 | `NOT-ADMIN-0011` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0011] | Critical | Untested |
| 12 | `NOT-ADMIN-0012` | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0012] | Critical | Untested |
| 13 | `NOT-ADMIN-0013` | GET /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0013] | Critical | Untested |
| 14 | `NOT-ADMIN-0014` | GET /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0014] | Critical | Untested |
| 15 | `NOT-ADMIN-0015` | GET /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0015] | Critical | Untested |
| 16 | `NOT-ADMIN-0016` | GET /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0016] | Major | Untested |
| 17 | `NOT-ADMIN-0017` | GET /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0017] | Critical | Untested |
| 18 | `NOT-ADMIN-0018` | GET /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0018] | Critical | Untested |
| 19 | `NOT-ADMIN-0019` | POST /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0019] | Critical | Untested |
| 20 | `NOT-ADMIN-0020` | POST /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0020] | Critical | Untested |
| 21 | `NOT-ADMIN-0021` | POST /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0021] | Critical | Untested |
| 22 | `NOT-ADMIN-0022` | POST /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0022] | Major | Untested |
| 23 | `NOT-ADMIN-0023` | POST /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0023] | Critical | Untested |
| 24 | `NOT-ADMIN-0024` | POST /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0024] | Critical | Untested |
| 25 | `NOT-ADMIN-0025` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0025] | Critical | Untested |
| 26 | `NOT-ADMIN-0026` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0026] | Critical | Untested |
| 27 | `NOT-ADMIN-0027` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0027] | Critical | Untested |
| 28 | `NOT-ADMIN-0028` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0028] | Major | Untested |
| 29 | `NOT-ADMIN-0029` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0029] | Critical | Untested |
| 30 | `NOT-ADMIN-0030` | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0030] | Critical | Untested |
| 31 | `NOT-ADMIN-0031` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0031] | Critical | Untested |
| 32 | `NOT-ADMIN-0032` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0032] | Critical | Untested |
| 33 | `NOT-ADMIN-0033` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0033] | Critical | Untested |
| 34 | `NOT-ADMIN-0034` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0034] | Major | Untested |
| 35 | `NOT-ADMIN-0035` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0035] | Critical | Untested |
| 36 | `NOT-ADMIN-0036` | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0036] | Critical | Untested |
| 37 | `NOT-ADMIN-0037` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0037] | Critical | Untested |
| 38 | `NOT-ADMIN-0038` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0038] | Critical | Untested |
| 39 | `NOT-ADMIN-0039` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0039] | Critical | Untested |
| 40 | `NOT-ADMIN-0040` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0040] | Major | Untested |
| 41 | `NOT-ADMIN-0041` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0041] | Critical | Untested |
| 42 | `NOT-ADMIN-0042` | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0042] | Critical | Untested |
| 43 | `NOT-ADMIN-0043` | GET /api/notifications/admin/push-status — Tất cả provider đều tắt và DB rỗng [NOT-ADMIN-0043] | Major | Untested |
| 44 | `NOT-ADMIN-0044` | GET /api/notifications/admin/push-status — Cả 3 kênh Firebase Server, WebPush và SMTP đều bật [NOT-ADMIN-0044] | Critical | Untested |
| 45 | `NOT-ADMIN-0045` | GET /api/notifications/admin/push-status — Chỉ Firebase Server bật, WebPush thiếu VAPID và SMTP tắt [NOT-ADMIN-0045] | Major | Untested |
| 46 | `NOT-ADMIN-0046` | GET /api/notifications/admin/push-status — Chỉ WebPush cấu hình đủ 5 khóa nhưng Firebase Server chưa nạp credential [NOT-ADMIN-0046] | Major | Untested |
| 47 | `NOT-ADMIN-0047` | GET /api/notifications/admin/push-status — Chỉ SMTP được cấu hình (Host + Port hợp lệ), Firebase tắt [NOT-ADMIN-0047] | Major | Untested |
| 48 | `NOT-ADMIN-0048` | GET /api/notifications/admin/push-status — SMTP có Host nhưng Port không phải số nguyên (`Port='abc'`) -> EmailConfigured = false [NOT-ADMIN-0048] | Major | Untested |
| 49 | `NOT-ADMIN-0049` | GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị WEB (5 thiết bị WEB, 0 ANDROID) [NOT-ADMIN-0049] | Major | Untested |
| 50 | `NOT-ADMIN-0050` | GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị ANDROID (4 thiết bị ANDROID, 0 WEB) [NOT-ADMIN-0050] | Major | Untested |
| 51 | `NOT-ADMIN-0051` | GET /api/notifications/admin/push-status — Đếm tổng hợp nhiều thiết bị của cùng một người dùng (1 user có 3 WEB + 2 ANDROID) [NOT-ADMIN-0051] | Major | Untested |
| 52 | `NOT-ADMIN-0052` | GET /api/notifications/admin/push-status — ActiveRecipientCount chỉ đếm dòng có IsActive = true, bỏ qua IsActive = false [NOT-ADMIN-0052] | Critical | Untested |
| 53 | `NOT-ADMIN-0053` | GET /api/notifications/admin/push-status — ActiveRecipientCount khi tất cả người nhận trong DB đều đã hết hạn (IsActive = false) [NOT-ADMIN-0053] | Major | Untested |
| 54 | `NOT-ADMIN-0054` | GET /api/notifications/admin/push-status — DeviceTokens của tài khoản đã hết hạn vẫn được phản ánh trong RegisteredDeviceCount [NOT-ADMIN-0054] | Major | Untested |
| 55 | `NOT-ADMIN-0055` | GET /api/notifications/admin/push-status — Cập nhật tức thì sau khi thêm mới rồi xóa bớt device token [NOT-ADMIN-0055] | Minor | Untested |
| 56 | `NOT-ADMIN-0056` | GET /api/notifications/admin/push-status — DI khởi tạo NotificationApplicationService với pushDispatcher=null và emailDispatcher=null [NOT-ADMIN-0056] | Major | Untested |
| 57 | `NOT-ADMIN-0057` | GET /api/notifications/admin/push-status — Kiểm tra bất biến read-only: gọi GET /admin/push-status không sửa dữ liệu [NOT-ADMIN-0057] | Minor | Untested |
| 58 | `NOT-ADMIN-0058` | GET /api/notifications/admin/push-status — Không lộ chuỗi kết nối SMTP hay nội dung Firebase JSON trong DTO push-status [NOT-ADMIN-0058] | Critical | Untested |
| 59 | `NOT-ADMIN-0059` | POST /api/notifications/admin/push-status — Sai HTTP method: POST /api/notifications/admin/push-status [NOT-ADMIN-0059] | Minor | Untested |
| 60 | `NOT-ADMIN-0060` | DELETE /api/notifications/admin/push-status — Sai HTTP method: DELETE /api/notifications/admin/push-status [NOT-ADMIN-0060] | Minor | Untested |
| 61 | `NOT-ADMIN-0061` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title rỗng `""` [NOT-ADMIN-0061] | Major | Untested |
| 62 | `NOT-ADMIN-0062` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title chỉ có khoảng trắng `"   "` [NOT-ADMIN-0062] | Major | Untested |
| 63 | `NOT-ADMIN-0063` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title = null [NOT-ADMIN-0063] | Major | Untested |
| 64 | `NOT-ADMIN-0064` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Title dài đúng 1 ký tự `"A"` [NOT-ADMIN-0064] | Major | Untested |
| 65 | `NOT-ADMIN-0065` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-ADMIN-0065] | Major | Untested |
| 66 | `NOT-ADMIN-0066` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Title dài đúng 150 ký tự [NOT-ADMIN-0066] | Major | Untested |
| 67 | `NOT-ADMIN-0067` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 150 ký tự kèm khoảng trắng bao ngoài (154 ký tự thô -> Trim còn 150) [NOT-ADMIN-0067] | Major | Untested |
| 68 | `NOT-ADMIN-0068` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Title dài 151 ký tự [NOT-ADMIN-0068] | Major | Untested |
| 69 | `NOT-ADMIN-0069` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title quá dài 500 ký tự [NOT-ADMIN-0069] | Minor | Untested |
| 70 | `NOT-ADMIN-0070` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message rỗng `""` [NOT-ADMIN-0070] | Major | Untested |
| 71 | `NOT-ADMIN-0071` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message chỉ có khoảng trắng và tab `" \t "` [NOT-ADMIN-0071] | Major | Untested |
| 72 | `NOT-ADMIN-0072` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message = null [NOT-ADMIN-0072] | Major | Untested |
| 73 | `NOT-ADMIN-0073` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Message dài đúng 1 ký tự [NOT-ADMIN-0073] | Major | Untested |
| 74 | `NOT-ADMIN-0074` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message có khoảng trắng bao ngoài được Trim sạch [NOT-ADMIN-0074] | Minor | Untested |
| 75 | `NOT-ADMIN-0075` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message nhiều dòng chứa ký tự xuống dòng `\n` [NOT-ADMIN-0075] | Major | Untested |
| 76 | `NOT-ADMIN-0076` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Message dài đúng 1000 ký tự [NOT-ADMIN-0076] | Major | Untested |
| 77 | `NOT-ADMIN-0077` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 1000 ký tự kèm khoảng trắng bao ngoài (Trim còn 1000) [NOT-ADMIN-0077] | Minor | Untested |
| 78 | `NOT-ADMIN-0078` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Message dài 1001 ký tự [NOT-ADMIN-0078] | Major | Untested |
| 79 | `NOT-ADMIN-0079` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message quá dài 3000 ký tự [NOT-ADMIN-0079] | Minor | Untested |
| 80 | `NOT-ADMIN-0080` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Cả Title và Message đều bỏ trống -> ưu tiên báo lỗi Title trước [NOT-ADMIN-0080] | Minor | Untested |
| 81 | `NOT-ADMIN-0081` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl = null -> gán mặc định `/announcements` [NOT-ADMIN-0081] | Major | Untested |
| 82 | `NOT-ADMIN-0082` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl rỗng `""` -> gán mặc định `/announcements` [NOT-ADMIN-0082] | Major | Untested |
| 83 | `NOT-ADMIN-0083` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl chỉ có khoảng trắng `"   "` -> gán mặc định `/announcements` [NOT-ADMIN-0083] | Minor | Untested |
| 84 | `NOT-ADMIN-0084` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ gốc `"/"` [NOT-ADMIN-0084] | Minor | Untested |
| 85 | `NOT-ADMIN-0085` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ sâu kèm query `"/recipes/501?tab=reviews"` [NOT-ADMIN-0085] | Major | Untested |
| 86 | `NOT-ADMIN-0086` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl nội bộ có khoảng trắng bao ngoài `"  /contests/3001  "` -> Trim hợp lệ [NOT-ADMIN-0086] | Major | Untested |
| 87 | `NOT-ADMIN-0087` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS hợp lệ `"https://jamesthew.example.com/gala"` [NOT-ADMIN-0087] | Major | Untested |
| 88 | `NOT-ADMIN-0088` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS viết hoa scheme `"HTTPS://jamesthew.example.com/event"` [NOT-ADMIN-0088] | Minor | Untested |
| 89 | `NOT-ADMIN-0089` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl protocol-relative `"//evil.example.test"` [NOT-ADMIN-0089] | Critical | Untested |
| 90 | `NOT-ADMIN-0090` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl `"///evil.example.test"`? (kiểm tra `StartsWith("//")`) [NOT-ADMIN-0090] | Critical | Untested |
| 91 | `NOT-ADMIN-0091` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL: `"javascript:alert(document.cookie)"` [NOT-ADMIN-0091] | Critical | Untested |
| 92 | `NOT-ADMIN-0092` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL có khoảng trắng đầu: `"  javascript:alert(1)  "` [NOT-ADMIN-0092] | Critical | Untested |
| 93 | `NOT-ADMIN-0093` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `data:text/html,<script>alert(1)</script>` [NOT-ADMIN-0093] | Critical | Untested |
| 94 | `NOT-ADMIN-0094` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `vbscript:msgbox(1)` [NOT-ADMIN-0094] | Major | Untested |
| 95 | `NOT-ADMIN-0095` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn URL ngoài không mã hóa `"http://jamesthew.example.com/promo"` [NOT-ADMIN-0095] | Critical | Untested |
| 96 | `NOT-ADMIN-0096` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `ftp://files.example.test/menu.pdf` [NOT-ADMIN-0096] | Minor | Untested |
| 97 | `NOT-ADMIN-0097` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn tương đối thiếu dấu gạch chéo đầu `"recipes/501"` [NOT-ADMIN-0097] | Major | Untested |
| 98 | `NOT-ADMIN-0098` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn dùng dấu gạch ngược Windows `"\\evil.test\share"` [NOT-ADMIN-0098] | Major | Untested |
| 99 | `NOT-ADMIN-0099` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `mailto:concierge@example.test` [NOT-ADMIN-0099] | Minor | Untested |
| 100 | `NOT-ADMIN-0100` | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn chuỗi URL gãy cú pháp `"https://"` không có host [NOT-ADMIN-0100] | Minor | Untested |
| 101 | `NOT-ADMIN-0101` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' gửi tới tất cả Recipient đang active cộng thêm user chỉ có DeviceToken [NOT-ADMIN-0101] | Critical | Untested |
| 102 | `NOT-ADMIN-0102` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' khử trùng lặp khi User 1 vừa có trong Recipients vừa có 3 dòng trong DeviceTokens [NOT-ADMIN-0102] | Critical | Untested |
| 103 | `NOT-ADMIN-0103` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' chỉ gửi cho MEMBER còn hạn (`IsActive && Role=='MEMBER' && SubscriptionEndUtc > now`) [NOT-ADMIN-0103] | Critical | Untested |
| 104 | `NOT-ADMIN-0104` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == null [NOT-ADMIN-0104] | Major | Untested |
| 105 | `NOT-ADMIN-0105` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == UtcNow đúng biên giây hiện tại [NOT-ADMIN-0105] | Major | Untested |
| 106 | `NOT-ADMIN-0106` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' không kéo theo user chỉ có DeviceToken như 'ALL' [NOT-ADMIN-0106] | Critical | Untested |
| 107 | `NOT-ADMIN-0107` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'FREE' gửi cho các Recipient active không thuộc nhóm VIP hiện hành [NOT-ADMIN-0107] | Critical | Untested |
| 108 | `NOT-ADMIN-0108` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường kèm khoảng trắng `'  vip  '` được chuẩn hóa thành `'VIP'` [NOT-ADMIN-0108] | Major | Untested |
| 109 | `NOT-ADMIN-0109` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'free'` được chuẩn hóa thành `'FREE'` [NOT-ADMIN-0109] | Minor | Untested |
| 110 | `NOT-ADMIN-0110` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'all'` được chuẩn hóa thành `'ALL'` [NOT-ADMIN-0110] | Minor | Untested |
| 111 | `NOT-ADMIN-0111` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0111] | Major | Untested |
| 112 | `NOT-ADMIN-0112` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience rỗng `""` -> trả lỗi 400 [NOT-ADMIN-0112] | Major | Untested |
| 113 | `NOT-ADMIN-0113` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience khoảng trắng `"   "` -> trả lỗi 400 [NOT-ADMIN-0113] | Minor | Untested |
| 114 | `NOT-ADMIN-0114` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'MEMBER'` -> trả lỗi 400 [NOT-ADMIN-0114] | Major | Untested |
| 115 | `NOT-ADMIN-0115` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'ADMIN'` -> trả lỗi 400 [NOT-ADMIN-0115] | Minor | Untested |
| 116 | `NOT-ADMIN-0116` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'CHEF'` -> trả lỗi 400 [NOT-ADMIN-0116] | Minor | Untested |
| 117 | `NOT-ADMIN-0117` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'GUEST'` -> trả lỗi 400 [NOT-ADMIN-0117] | Minor | Untested |
| 118 | `NOT-ADMIN-0118` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='VIP' -> trả lỗi 400 không phát lệnh rỗng [NOT-ADMIN-0118] | Critical | Untested |
| 119 | `NOT-ADMIN-0119` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='FREE' (toàn bộ hệ thống đều là VIP còn hạn) [NOT-ADMIN-0119] | Major | Untested |
| 120 | `NOT-ADMIN-0120` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận cho Audience='ALL' (DB rỗng cả Recipients lẫn DeviceTokens) [NOT-ADMIN-0120] | Major | Untested |
| 121 | `NOT-ADMIN-0121` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mặc định `SendEmail` trong DTO là `true` khi client không truyền cờ `sendEmail` [NOT-ADMIN-0121] | Critical | Untested |
| 122 | `NOT-ADMIN-0122` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: false` khi SMTP đang bật -> không gửi bất kỳ email nào [NOT-ADMIN-0122] | Critical | Untested |
| 123 | `NOT-ADMIN-0123` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: true` nhưng SMTP chưa cấu hình -> vẫn gửi in-app/SignalR/FCM thành công [NOT-ADMIN-0123] | Major | Untested |
| 124 | `NOT-ADMIN-0124` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khử trùng địa chỉ email khi 2 UserId có cùng Email trong NotificationRecipients [NOT-ADMIN-0124] | Major | Untested |
| 125 | `NOT-ADMIN-0125` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Bỏ qua an toàn các Recipient có Email rỗng/khoảng trắng khi gửi kèm Email [NOT-ADMIN-0125] | Major | Untested |
| 126 | `NOT-ADMIN-0126` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Một phần email gửi lỗi qua SMTP (1/3 địa chỉ bị SMTP từ chối) không làm hỏng kết quả broadcast [NOT-ADMIN-0126] | Major | Untested |
| 127 | `NOT-ADMIN-0127` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mã hóa HTML chống XSS trong nội dung Email gửi từ Admin Broadcast [NOT-ADMIN-0127] | Critical | Untested |
| 128 | `NOT-ADMIN-0128` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo realtime SignalR `notificationReceived` tới đúng từng group `userId.ToString()` [NOT-ADMIN-0128] | Critical | Untested |
| 129 | `NOT-ADMIN-0129` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo FCM push tới toàn bộ thiết bị của tập người nhận broadcast [NOT-ADMIN-0129] | Critical | Untested |
| 130 | `NOT-ADMIN-0130` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Định dạng khóa `EventKey` của broadcast dùng GUID mới cho phép gửi 2 thông báo cùng nội dung liên tiếp [NOT-ADMIN-0130] | Major | Untested |
| 131 | `NOT-ADMIN-0131` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra các trường phản hồi trong `AdminBroadcastNotificationResultDto` [NOT-ADMIN-0131] | Major | Untested |
| 132 | `NOT-ADMIN-0132` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Trường `Category` tùy chọn trong request (`'PROMO'`, `'SYSTEM'`, `null`) không gây lỗi xử lý [NOT-ADMIN-0132] | Minor | Untested |
| 133 | `NOT-ADMIN-0133` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tất cả bản ghi tạo từ broadcast đều khởi tạo `IsRead = false` [NOT-ADMIN-0133] | Major | Untested |
| 134 | `NOT-ADMIN-0134` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast quy mô lớn tới 600 người nhận trong một lệnh gọi [NOT-ADMIN-0134] | Major | Untested |
| 135 | `NOT-ADMIN-0135` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` nhưng vẫn còn DeviceToken trên máy -> vẫn nhận khi `Audience='ALL'` [NOT-ADMIN-0135] | Major | Untested |
| 136 | `NOT-ADMIN-0136` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` và còn DeviceToken -> KHÔNG nhận khi `Audience='FREE'` [NOT-ADMIN-0136] | Major | Untested |
| 137 | `NOT-ADMIN-0137` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='ADMIN'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0137] | Major | Untested |
| 138 | `NOT-ADMIN-0138` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='CHEF'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0138] | Minor | Untested |
| 139 | `NOT-ADMIN-0139` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Member có `Role='MEMBER'`, `IsActive=true`, `SubscriptionEndUtc=+30d` bị loại hoàn toàn khỏi `Audience='FREE'` [NOT-ADMIN-0139] | Critical | Untested |
| 140 | `NOT-ADMIN-0140` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` mặc định truyền đúng `'/announcements'` xuống cả Email template lẫn FCM data [NOT-ADMIN-0140] | Major | Untested |
| 141 | `NOT-ADMIN-0141` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` tương đối `'/recipes/88'` truyền đồng bộ qua In-App, SignalR, FCM và Email [NOT-ADMIN-0141] | Major | Untested |
| 142 | `NOT-ADMIN-0142` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` HTTPS ngoài truyền đồng bộ qua cả 4 kênh [NOT-ADMIN-0142] | Minor | Untested |
| 143 | `NOT-ADMIN-0143` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Payload JSON sai cú pháp gửi vào `/admin/broadcast` [NOT-ADMIN-0143] | Major | Untested |
| 144 | `NOT-ADMIN-0144` | GET /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: GET /api/notifications/admin/broadcast [NOT-ADMIN-0144] | Minor | Untested |
| 145 | `NOT-ADMIN-0145` | PUT /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: PUT /api/notifications/admin/broadcast [NOT-ADMIN-0145] | Minor | Untested |
| 146 | `NOT-ADMIN-0146` | DELETE /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: DELETE /api/notifications/admin/broadcast [NOT-ADMIN-0146] | Minor | Untested |
| 147 | `NOT-ADMIN-0147` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra mốc thời gian `SentAtUtc` khớp với `CreatedAt` của các bản ghi `NotificationRecord` vừa tạo [NOT-ADMIN-0147] | Minor | Untested |
| 148 | `NOT-ADMIN-0148` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast chứa ký tự tiếng Việt Unicode trong Title/Message hiển thị đúng trên cả 4 kênh [NOT-ADMIN-0148] | Major | Untested |
| 149 | `NOT-ADMIN-0149` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi FCM transport tắt (`IsConfigured=false`) nhưng SMTP bật -> `firebasePushEnabled=false, emailEnabled=true` [NOT-ADMIN-0149] | Minor | Untested |
| 150 | `NOT-ADMIN-0150` | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi cả FCM và SMTP đều tắt -> vẫn lưu In-App và đẩy SignalR thành công [NOT-ADMIN-0150] | Major | Untested |
| 151 | `NOT-ADMIN-0151` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Danh sách lịch rỗng khi chưa cấu hình [NOT-ADMIN-0151] | Major | Untested |
| 152 | `NOT-ADMIN-0152` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Thứ tự sắp xếp: lịch đang bật (IsEnabled=true) đứng trước lịch tạm dừng, sau đó mới nhất trước [NOT-ADMIN-0152] | Major | Untested |
| 153 | `NOT-ADMIN-0153` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc cho CreatedAtUtc và LastTriggeredUtc = null [NOT-ADMIN-0153] | Minor | Untested |
| 154 | `NOT-ADMIN-0154` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc khi LastTriggeredUtc đã có giá trị [NOT-ADMIN-0154] | Minor | Untested |
| 155 | `NOT-ADMIN-0155` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Fallback TargetUrl = '/announcements' khi cột DB lưu null [NOT-ADMIN-0155] | Minor | Untested |
| 156 | `NOT-ADMIN-0156` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Trả đủ thông tin lịch DAILY và MONTHLY (DayOfMonth, HourLocal, MinuteLocal, TimeZoneOffsetMinutes, SendEmail) [NOT-ADMIN-0156] | Major | Untested |
| 157 | `NOT-ADMIN-0157` | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tính bất biến read-only khi tải danh sách lịch [NOT-ADMIN-0157] | Minor | Untested |
| 158 | `NOT-ADMIN-0158` | PUT /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PUT /api/notifications/admin/schedules [NOT-ADMIN-0158] | Minor | Untested |
| 159 | `NOT-ADMIN-0159` | DELETE /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: DELETE trực tiếp trên collection `/admin/schedules` không kèm ID [NOT-ADMIN-0159] | Minor | Untested |
| 160 | `NOT-ADMIN-0160` | PATCH /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PATCH trực tiếp trên `/admin/schedules` [NOT-ADMIN-0160] | Minor | Untested |
| 161 | `NOT-ADMIN-0161` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY chuẩn với các giá trị mặc định (9:00 UTC+7, ALL, SendEmail=false) [NOT-ADMIN-0161] | Critical | Untested |
| 162 | `NOT-ADMIN-0162` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch MONTHLY chuẩn cho nhóm VIP có bật gửi Email [NOT-ADMIN-0162] | Critical | Untested |
| 163 | `NOT-ADMIN-0163` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY có gửi kèm DayOfMonth=20 -> hệ thống tự ép DayOfMonth về null [NOT-ADMIN-0163] | Major | Untested |
| 164 | `NOT-ADMIN-0164` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title rỗng `""` khi tạo lịch [NOT-ADMIN-0164] | Major | Untested |
| 165 | `NOT-ADMIN-0165` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title chỉ chứa khoảng trắng [NOT-ADMIN-0165] | Major | Untested |
| 166 | `NOT-ADMIN-0166` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên 1 ký tự [NOT-ADMIN-0166] | Minor | Untested |
| 167 | `NOT-ADMIN-0167` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên tối đa 150 ký tự [NOT-ADMIN-0167] | Major | Untested |
| 168 | `NOT-ADMIN-0168` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title vượt biên 151 ký tự [NOT-ADMIN-0168] | Major | Untested |
| 169 | `NOT-ADMIN-0169` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message rỗng `""` khi tạo lịch [NOT-ADMIN-0169] | Major | Untested |
| 170 | `NOT-ADMIN-0170` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message chỉ chứa khoảng trắng [NOT-ADMIN-0170] | Major | Untested |
| 171 | `NOT-ADMIN-0171` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message dài đúng biên tối đa 1000 ký tự [NOT-ADMIN-0171] | Major | Untested |
| 172 | `NOT-ADMIN-0172` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message vượt biên 1001 ký tự [NOT-ADMIN-0172] | Major | Untested |
| 173 | `NOT-ADMIN-0173` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience chữ thường `'  free  '` -> chuẩn hóa thành `'FREE'` [NOT-ADMIN-0173] | Major | Untested |
| 174 | `NOT-ADMIN-0174` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0174] | Minor | Untested |
| 175 | `NOT-ADMIN-0175` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience rỗng `""` -> lỗi 400 [NOT-ADMIN-0175] | Major | Untested |
| 176 | `NOT-ADMIN-0176` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience không hợp lệ `'SUBSCRIBERS'` -> lỗi 400 [NOT-ADMIN-0176] | Major | Untested |
| 177 | `NOT-ADMIN-0177` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'  daily  '` -> chuẩn hóa `'DAILY'` [NOT-ADMIN-0177] | Minor | Untested |
| 178 | `NOT-ADMIN-0178` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'monthly'` kèm `dayOfMonth=1` -> chuẩn hóa `'MONTHLY'` [NOT-ADMIN-0178] | Major | Untested |
| 179 | `NOT-ADMIN-0179` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = null -> mặc định `'DAILY'` [NOT-ADMIN-0179] | Minor | Untested |
| 180 | `NOT-ADMIN-0180` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency rỗng `""` -> lỗi 400 [NOT-ADMIN-0180] | Major | Untested |
| 181 | `NOT-ADMIN-0181` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'WEEKLY'` -> lỗi 400 [NOT-ADMIN-0181] | Major | Untested |
| 182 | `NOT-ADMIN-0182` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'HOURLY'` -> lỗi 400 [NOT-ADMIN-0182] | Minor | Untested |
| 183 | `NOT-ADMIN-0183` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY nhưng thiếu DayOfMonth (null) -> lỗi 400 [NOT-ADMIN-0183] | Critical | Untested |
| 184 | `NOT-ADMIN-0184` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 0 (dưới biên) -> lỗi 400 [NOT-ADMIN-0184] | Major | Untested |
| 185 | `NOT-ADMIN-0185` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = -5 -> lỗi 400 [NOT-ADMIN-0185] | Minor | Untested |
| 186 | `NOT-ADMIN-0186` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên dưới DayOfMonth = 1 -> hợp lệ 200 [NOT-ADMIN-0186] | Major | Untested |
| 187 | `NOT-ADMIN-0187` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 28 -> hợp lệ 200 [NOT-ADMIN-0187] | Minor | Untested |
| 188 | `NOT-ADMIN-0188` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 29 (ngày năm nhuận) -> hợp lệ 200 [NOT-ADMIN-0188] | Minor | Untested |
| 189 | `NOT-ADMIN-0189` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 30 -> hợp lệ 200 [NOT-ADMIN-0189] | Minor | Untested |
| 190 | `NOT-ADMIN-0190` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên trên DayOfMonth = 31 -> hợp lệ 200 [NOT-ADMIN-0190] | Major | Untested |
| 191 | `NOT-ADMIN-0191` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 32 (vượt biên) -> lỗi 400 [NOT-ADMIN-0191] | Major | Untested |
| 192 | `NOT-ADMIN-0192` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới HourLocal = 0 (nửa đêm 00:00) -> hợp lệ 200 [NOT-ADMIN-0192] | Major | Untested |
| 193 | `NOT-ADMIN-0193` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên HourLocal = 23 (23:59) -> hợp lệ 200 [NOT-ADMIN-0193] | Major | Untested |
| 194 | `NOT-ADMIN-0194` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên HourLocal = -1 -> lỗi 400 [NOT-ADMIN-0194] | Major | Untested |
| 195 | `NOT-ADMIN-0195` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên HourLocal = 24 -> lỗi 400 [NOT-ADMIN-0195] | Major | Untested |
| 196 | `NOT-ADMIN-0196` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới MinuteLocal = 0 -> hợp lệ 200 [NOT-ADMIN-0196] | Minor | Untested |
| 197 | `NOT-ADMIN-0197` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên MinuteLocal = 59 -> hợp lệ 200 [NOT-ADMIN-0197] | Major | Untested |
| 198 | `NOT-ADMIN-0198` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên MinuteLocal = -1 -> lỗi 400 [NOT-ADMIN-0198] | Major | Untested |
| 199 | `NOT-ADMIN-0199` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên MinuteLocal = 60 -> lỗi 400 [NOT-ADMIN-0199] | Major | Untested |
| 200 | `NOT-ADMIN-0200` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới múi giờ TimeZoneOffsetMinutes = -720 (UTC-12) -> hợp lệ 200 [NOT-ADMIN-0200] | Major | Untested |
| 201 | `NOT-ADMIN-0201` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ chuẩn UTC TimeZoneOffsetMinutes = 0 -> hợp lệ 200 [NOT-ADMIN-0201] | Minor | Untested |
| 202 | `NOT-ADMIN-0202` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ lẻ TimeZoneOffsetMinutes = 330 (Ấn Độ UTC+5:30) -> hợp lệ 200 [NOT-ADMIN-0202] | Minor | Untested |
| 203 | `NOT-ADMIN-0203` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên múi giờ TimeZoneOffsetMinutes = 840 (Kiribati UTC+14) -> hợp lệ 200 [NOT-ADMIN-0203] | Major | Untested |
| 204 | `NOT-ADMIN-0204` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên múi giờ TimeZoneOffsetMinutes = -721 -> lỗi 400 [NOT-ADMIN-0204] | Major | Untested |
| 205 | `NOT-ADMIN-0205` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên múi giờ TimeZoneOffsetMinutes = 841 -> lỗi 400 [NOT-ADMIN-0205] | Major | Untested |
| 206 | `NOT-ADMIN-0206` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl nội bộ hợp lệ `'/contests'` khi tạo lịch [NOT-ADMIN-0206] | Major | Untested |
| 207 | `NOT-ADMIN-0207` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl tuyệt đối HTTPS hợp lệ khi tạo lịch [NOT-ADMIN-0207] | Minor | Untested |
| 208 | `NOT-ADMIN-0208` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl = null -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0208] | Minor | Untested |
| 209 | `NOT-ADMIN-0209` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl rỗng `""` -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0209] | Minor | Untested |
| 210 | `NOT-ADMIN-0210` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `//evil.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0210] | Critical | Untested |
| 211 | `NOT-ADMIN-0211` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `javascript:alert(1)` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0211] | Critical | Untested |
| 212 | `NOT-ADMIN-0212` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `http://insecure.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0212] | Major | Untested |
| 213 | `NOT-ADMIN-0213` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl thiếu dấu `/` đầu `tips/daily` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0213] | Major | Untested |
| 214 | `NOT-ADMIN-0214` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch không kích hoạt phát thông báo ngay lập tức (LastTriggeredUtc == null) [NOT-ADMIN-0214] | Critical | Untested |
| 215 | `NOT-ADMIN-0215` | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Cho phép tạo lịch cho Audience='VIP' ngay cả khi hiện tại hệ thống chưa có VIP nào [NOT-ADMIN-0215] | Major | Untested |
| 216 | `NOT-ADMIN-0216` | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Tạm dừng lịch đang bật (IsEnabled: true -> false) [NOT-ADMIN-0216] | Critical | Untested |
| 217 | `NOT-ADMIN-0217` | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Bật lại lịch đang tạm dừng (IsEnabled: false -> true) [NOT-ADMIN-0217] | Critical | Untested |
| 218 | `NOT-ADMIN-0218` | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle khứ hồi 2 lần liên tiếp (true -> false -> true) bảo toàn mọi cấu hình khác [NOT-ADMIN-0218] | Major | Untested |
| 219 | `NOT-ADMIN-0219` | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle không làm mất giá trị LastTriggeredUtc đã ghi nhận trước đó [NOT-ADMIN-0219] | Critical | Untested |
| 220 | `NOT-ADMIN-0220` | PATCH /api/notifications/admin/schedules/999999/toggle — Quản lý lịch định kỳ: Toggle scheduleId dương không tồn tại -> trả 404 Not Found [NOT-ADMIN-0220] | Major | Untested |
| 221 | `NOT-ADMIN-0221` | PATCH /api/notifications/admin/schedules/0/toggle — Quản lý lịch định kỳ: Toggle scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0221] | Minor | Untested |
| 222 | `NOT-ADMIN-0222` | PATCH /api/notifications/admin/schedules/-1/toggle — Quản lý lịch định kỳ: Toggle scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0222] | Minor | Untested |
| 223 | `NOT-ADMIN-0223` | PATCH /api/notifications/admin/schedules/abc/toggle — Quản lý lịch định kỳ: Toggle với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0223] | Minor | Untested |
| 224 | `NOT-ADMIN-0224` | GET /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng GET thay vì PATCH trên `/toggle` [NOT-ADMIN-0224] | Minor | Untested |
| 225 | `NOT-ADMIN-0225` | POST /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng POST thay vì PATCH trên `/toggle` [NOT-ADMIN-0225] | Minor | Untested |
| 226 | `NOT-ADMIN-0226` | DELETE /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng DELETE trên `/toggle` [NOT-ADMIN-0226] | Minor | Untested |
| 227 | `NOT-ADMIN-0227` | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Cô lập: toggle ScheduleId=1 không ảnh hưởng trạng thái IsEnabled của ScheduleId=2 [NOT-ADMIN-0227] | Major | Untested |
| 228 | `NOT-ADMIN-0228` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang bật tới tập người nhận hợp lệ [NOT-ADMIN-0228] | Critical | Untested |
| 229 | `NOT-ADMIN-0229` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang tạm dừng (IsEnabled=false) vẫn được phép chạy thủ công [NOT-ADMIN-0229] | Critical | Untested |
| 230 | `NOT-ADMIN-0230` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Bấm run-now 2 lần liên tiếp trong cùng một ngày đều phát thông báo nhờ periodKey `manual.{guid}` [NOT-ADMIN-0230] | Critical | Untested |
| 231 | `NOT-ADMIN-0231` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now cập nhật LastTriggeredUtc khiến worker tự động trong cùng ngày đó không bắn lặp lần nữa [NOT-ADMIN-0231] | Critical | Untested |
| 232 | `NOT-ADMIN-0232` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = false khi run-now không gửi email dù SMTP đang bật [NOT-ADMIN-0232] | Major | Untested |
| 233 | `NOT-ADMIN-0233` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = true nhưng SMTP tắt khi run-now [NOT-ADMIN-0233] | Major | Untested |
| 234 | `NOT-ADMIN-0234` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Định dạng EventKey chuẩn `admin.schedule:{scheduleId}:manual.{guid}:user:{userId}` [NOT-ADMIN-0234] | Major | Untested |
| 235 | `NOT-ADMIN-0235` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now khi tập Audience hiện tại có 0 người nhận đủ điều kiện -> trả 400 Bad Request [NOT-ADMIN-0235] | Major | Untested |
| 236 | `NOT-ADMIN-0236` | POST /api/notifications/admin/schedules/999999/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId không tồn tại -> trả 400 Bad Request theo contract controller hiện hành [NOT-ADMIN-0236] | Major | Untested |
| 237 | `NOT-ADMIN-0237` | POST /api/notifications/admin/schedules/0/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId = 0 -> trả 400 Bad Request [NOT-ADMIN-0237] | Minor | Untested |
| 238 | `NOT-ADMIN-0238` | POST /api/notifications/admin/schedules/-5/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId âm (-5) -> trả 400 Bad Request [NOT-ADMIN-0238] | Minor | Untested |
| 239 | `NOT-ADMIN-0239` | POST /api/notifications/admin/schedules/abc/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0239] | Minor | Untested |
| 240 | `NOT-ADMIN-0240` | GET /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi GET trên `/run-now` phải bị từ chối 405 (chống kích hoạt nhầm khi prefetch link) [NOT-ADMIN-0240] | Critical | Untested |
| 241 | `NOT-ADMIN-0241` | PUT /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT trên `/run-now` [NOT-ADMIN-0241] | Minor | Untested |
| 242 | `NOT-ADMIN-0242` | DELETE /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi DELETE trên `/run-now` [NOT-ADMIN-0242] | Minor | Untested |
| 243 | `NOT-ADMIN-0243` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='ALL' bao gồm cả thiết bị trong DeviceTokens [NOT-ADMIN-0243] | Major | Untested |
| 244 | `NOT-ADMIN-0244` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='FREE' chỉ gửi cho tài khoản không phải VIP [NOT-ADMIN-0244] | Major | Untested |
| 245 | `NOT-ADMIN-0245` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now chia lô an toàn trên 550 người nhận (`Chunk(500)`) [NOT-ADMIN-0245] | Major | Untested |
| 246 | `NOT-ADMIN-0246` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now đẩy SignalR và FCM đồng bộ với bản ghi đã lưu [NOT-ADMIN-0246] | Major | Untested |
| 247 | `NOT-ADMIN-0247` | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now khi cột TargetUrl trong DB là null -> fallback an toàn về `'/announcements'` [NOT-ADMIN-0247] | Minor | Untested |
| 248 | `NOT-ADMIN-0248` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang bật thành công [NOT-ADMIN-0248] | Critical | Untested |
| 249 | `NOT-ADMIN-0249` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang tạm dừng thành công [NOT-ADMIN-0249] | Major | Untested |
| 250 | `NOT-ADMIN-0250` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi GET /admin/schedules sau khi DELETE xác nhận lịch đã biến mất [NOT-ADMIN-0250] | Major | Untested |
| 251 | `NOT-ADMIN-0251` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi DELETE lần thứ hai trên cùng scheduleId đã xóa -> trả 404 Not Found [NOT-ADMIN-0251] | Major | Untested |
| 252 | `NOT-ADMIN-0252` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi PATCH /toggle hoặc POST /run-now trên lịch vừa bị xóa -> từ chối hợp lệ [NOT-ADMIN-0252] | Major | Untested |
| 253 | `NOT-ADMIN-0253` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch KHÔNG xóa các thông báo lịch sử đã từng gửi tới hộp thư người dùng [NOT-ADMIN-0253] | Critical | Untested |
| 254 | `NOT-ADMIN-0254` | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Cô lập: xóa ScheduleId=1 không ảnh hưởng ScheduleId=2 [NOT-ADMIN-0254] | Major | Untested |
| 255 | `NOT-ADMIN-0255` | DELETE /api/notifications/admin/schedules/999999 — Quản lý lịch định kỳ: Xóa scheduleId không tồn tại -> trả 404 Not Found [NOT-ADMIN-0255] | Major | Untested |
| 256 | `NOT-ADMIN-0256` | DELETE /api/notifications/admin/schedules/0 — Quản lý lịch định kỳ: Xóa scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0256] | Minor | Untested |
| 257 | `NOT-ADMIN-0257` | DELETE /api/notifications/admin/schedules/-1 — Quản lý lịch định kỳ: Xóa scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0257] | Minor | Untested |
| 258 | `NOT-ADMIN-0258` | DELETE /api/notifications/admin/schedules/abc — Quản lý lịch định kỳ: Xóa scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0258] | Minor | Untested |
| 259 | `NOT-ADMIN-0259` | PUT /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT `/api/notifications/admin/schedules/1` [NOT-ADMIN-0259] | Minor | Untested |
| 260 | `NOT-ADMIN-0260` | POST /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi POST `/api/notifications/admin/schedules/1` [NOT-ADMIN-0260] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-ADMIN-0001 — GET /api/notifications/admin/push-status — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0001 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-ADMIN-0002 — GET /api/notifications/admin/push-status — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0002 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-ADMIN-0003 — GET /api/notifications/admin/push-status — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0003 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-ADMIN-0004 — GET /api/notifications/admin/push-status — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0004 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-ADMIN-0005 — GET /api/notifications/admin/push-status — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0005 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-ADMIN-0006 — GET /api/notifications/admin/push-status — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0006 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/push-status` (Xem trạng thái kết nối Push/Email (push-status)) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `GET /api/notifications/admin/push-status`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-ADMIN-0007 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0007 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-ADMIN-0008 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0008 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-ADMIN-0009 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0009 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-ADMIN-0010 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0010 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-ADMIN-0011 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0011 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-ADMIN-0012 — POST /api/notifications/admin/broadcast — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0012 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/broadcast` (Gửi thông báo quảng bá (broadcast)) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: {"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `POST /api/notifications/admin/broadcast`; Body: `{"title":"QA Notice","message":"Hello","audience":"ALL","sendEmail":false}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-ADMIN-0013 — GET /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0013 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-ADMIN-0014 — GET /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0014 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-ADMIN-0015 — GET /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0015 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-ADMIN-0016 — GET /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0016 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-ADMIN-0017 — GET /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0017 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-ADMIN-0018 — GET /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0018 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `GET /api/notifications/admin/schedules` (Lấy danh sách lịch thông báo định kỳ) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `GET /api/notifications/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-ADMIN-0019 — POST /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0019 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-ADMIN-0020 — POST /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0020 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-ADMIN-0021 — POST /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0021 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-ADMIN-0022 — POST /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0022 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-ADMIN-0023 — POST /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0023 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-ADMIN-0024 — POST /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0024 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules` (Tạo mới lịch thông báo định kỳ) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `POST /api/notifications/admin/schedules`; Body: `{"title":"Daily QA","message":"Tip","frequency":"DAILY","hourLocal":9,"minuteLocal":0,"audience":"ALL"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-ADMIN-0025 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0025 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-ADMIN-0026 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0026 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-ADMIN-0027 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0027 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-ADMIN-0028 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0028 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-ADMIN-0029 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0029 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-ADMIN-0030 — PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0030 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `PATCH /api/notifications/admin/schedules/1/toggle` (Bật/tạm dừng lịch định kỳ (toggle)) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-ADMIN-0031 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0031 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-ADMIN-0032 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0032 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-ADMIN-0033 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0033 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-ADMIN-0034 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0034 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-ADMIN-0035 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0035 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-ADMIN-0036 — POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0036 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `POST /api/notifications/admin/schedules/1/run-now` (Kích hoạt chạy ngay lịch định kỳ (run-now)) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `POST /api/notifications/admin/schedules/1/run-now`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-ADMIN-0037 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0037 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Chưa đăng nhập (không có Bearer token) [NOT-ADMIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: Chưa đăng nhập (không có Bearer token). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chưa đăng nhập (không có Bearer token); Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; DB và các kênh SignalR/FCM/SMTP không phát sinh bất kỳ thay đổi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-ADMIN-0038 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0038 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: JWT Admin đã hết hạn [NOT-ADMIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: JWT Admin đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT role=ADMIN nhưng exp < UtcNow>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: JWT Admin đã hết hạn; Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ClockSkew=0`; không thực thi thao tác quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-ADMIN-0039 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0039 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member còn hạn VIP (Role = MEMBER) [NOT-ADMIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: Member còn hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (Role = MEMBER); Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden do `[Authorize(Roles = "ADMIN")]`; không lộ dữ liệu quản trị, không ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-ADMIN-0040 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0040 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Member hết hạn VIP (Role = MEMBER) [NOT-ADMIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: Member hết hạn VIP (Role = MEMBER). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn VIP (Role = MEMBER); Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; từ chối hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-ADMIN-0041 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0041 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Tài khoản Đầu bếp (Role = CHEF) [NOT-ADMIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: Tài khoản Đầu bếp (Role = CHEF). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Đầu bếp (Role = CHEF); Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 403 Forbidden; chỉ `ADMIN` mới có quyền vận hành trung tâm thông báo hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-ADMIN-0042 — DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0042 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Phân quyền RBAC: Quản trị viên hợp lệ (Role = ADMIN) [NOT-ADMIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kiểm soát quyền `[Authorize(Roles = "ADMIN")]` trên `DELETE /api/notifications/admin/schedules/1` (Xóa lịch thông báo định kỳ) với tác nhân: Quản trị viên hợp lệ (Role = ADMIN). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed Recipient User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=+15d`) và ScheduleId=1 (`IsEnabled=true, Audience='ALL'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra bảng `Notifications`/`NotificationSchedules` và số lệnh gọi tới SignalR/FCM/SMTP spy. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Quản trị viên hợp lệ (Role = ADMIN); Request: `DELETE /api/notifications/admin/schedules/1`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true` và thực hiện đúng nghiệp vụ của endpoint quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (Admin endpoints `[Authorize(Roles = "ADMIN")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-ADMIN-0043 — GET /api/notifications/admin/push-status — Tất cả provider đều tắt và DB rỗng [NOT-ADMIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0043 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Tất cả provider đều tắt và DB rỗng [NOT-ADMIN-0043] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Tất cả provider đều tắt và DB rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=False, WebPush=False, Email=False; 0 device, 0 recipient. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=False, WebPush=False, SMTP=False; Seed: 0 device, 0 recipient. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `firebaseEnabled=false, webPushConfigured=false, emailConfigured=false`, tất cả 4 bộ đếm đều bằng `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-ADMIN-0044 — GET /api/notifications/admin/push-status — Cả 3 kênh Firebase Server, WebPush và SMTP đều bật [NOT-ADMIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0044 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Cả 3 kênh Firebase Server, WebPush và SMTP đều bật [NOT-ADMIN-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Cả 3 kênh Firebase Server, WebPush và SMTP đều bật. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 1 WEB, 1 ANDROID, 2 active recipient. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 1 WEB, 1 ANDROID, 2 active recipient. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 3 cờ `true`, `registeredDeviceCount=2, webDeviceCount=1, androidDeviceCount=1, activeRecipientCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-ADMIN-0045 — GET /api/notifications/admin/push-status — Chỉ Firebase Server bật, WebPush thiếu VAPID và SMTP tắt [NOT-ADMIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0045 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Chỉ Firebase Server bật, WebPush thiếu VAPID và SMTP tắt [NOT-ADMIN-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Chỉ Firebase Server bật, WebPush thiếu VAPID và SMTP tắt. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=False, Email=False; 2 ANDROID device. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=False, SMTP=False; Seed: 2 ANDROID device. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `firebaseEnabled=true, webPushConfigured=false, emailConfigured=false, androidDeviceCount=2, webDeviceCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-ADMIN-0046 — GET /api/notifications/admin/push-status — Chỉ WebPush cấu hình đủ 5 khóa nhưng Firebase Server chưa nạp credential [NOT-ADMIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0046 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Chỉ WebPush cấu hình đủ 5 khóa nhưng Firebase Server chưa nạp credential [NOT-ADMIN-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Chỉ WebPush cấu hình đủ 5 khóa nhưng Firebase Server chưa nạp credential. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=False, WebPush=True, Email=False; 0 device. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=False, WebPush=True, SMTP=False; Seed: 0 device. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `firebaseEnabled=false, webPushConfigured=true, emailConfigured=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-ADMIN-0047 — GET /api/notifications/admin/push-status — Chỉ SMTP được cấu hình (Host + Port hợp lệ), Firebase tắt [NOT-ADMIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0047 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Chỉ SMTP được cấu hình (Host + Port hợp lệ), Firebase tắt [NOT-ADMIN-0047] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Chỉ SMTP được cấu hình (Host + Port hợp lệ), Firebase tắt. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=False, WebPush=False, Email=True; 3 active recipient. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=False, WebPush=False, SMTP=True; Seed: 3 active recipient. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `emailConfigured=true, firebaseEnabled=false, activeRecipientCount=3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-ADMIN-0048 — GET /api/notifications/admin/push-status — SMTP có Host nhưng Port không phải số nguyên (`Port='abc'`) -> EmailConfigured = false [NOT-ADMIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0048 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — SMTP có Host nhưng Port không phải số nguyên (`Port='abc'`) -> EmailConfigured = false [NOT-ADMIN-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: SMTP có Host nhưng Port không phải số nguyên (`Port='abc'`) -> EmailConfigured = false. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=False, WebPush=False, Email=False; Smtp:Host='smtp.test', Smtp:Port='abc'. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=False, WebPush=False, SMTP=False; Seed: Smtp:Host='smtp.test', Smtp:Port='abc'. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `emailConfigured=false` đúng theo `int.TryParse` trong `EmailDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-ADMIN-0049 — GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị WEB (5 thiết bị WEB, 0 ANDROID) [NOT-ADMIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0049 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị WEB (5 thiết bị WEB, 0 ANDROID) [NOT-ADMIN-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Đếm chính xác khi chỉ có thiết bị WEB (5 thiết bị WEB, 0 ANDROID). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 5 dòng `Platform='WEB'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 5 dòng `Platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `webDeviceCount=5, androidDeviceCount=0, registeredDeviceCount=5`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-ADMIN-0050 — GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị ANDROID (4 thiết bị ANDROID, 0 WEB) [NOT-ADMIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0050 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Đếm chính xác khi chỉ có thiết bị ANDROID (4 thiết bị ANDROID, 0 WEB) [NOT-ADMIN-0050] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Đếm chính xác khi chỉ có thiết bị ANDROID (4 thiết bị ANDROID, 0 WEB). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 4 dòng `Platform='ANDROID'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 4 dòng `Platform='ANDROID'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `webDeviceCount=0, androidDeviceCount=4, registeredDeviceCount=4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-ADMIN-0051 — GET /api/notifications/admin/push-status — Đếm tổng hợp nhiều thiết bị của cùng một người dùng (1 user có 3 WEB + 2 ANDROID) [NOT-ADMIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0051 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Đếm tổng hợp nhiều thiết bị của cùng một người dùng (1 user có 3 WEB + 2 ANDROID) [NOT-ADMIN-0051] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Đếm tổng hợp nhiều thiết bị của cùng một người dùng (1 user có 3 WEB + 2 ANDROID). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; User 2001 có 3 WEB + 2 ANDROID. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: User 2001 có 3 WEB + 2 ANDROID. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; đếm theo số lượng thiết bị đăng ký (`webDeviceCount=3, androidDeviceCount=2, registeredDeviceCount=5`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-ADMIN-0052 — GET /api/notifications/admin/push-status — ActiveRecipientCount chỉ đếm dòng có IsActive = true, bỏ qua IsActive = false [NOT-ADMIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0052 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — ActiveRecipientCount chỉ đếm dòng có IsActive = true, bỏ qua IsActive = false [NOT-ADMIN-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: ActiveRecipientCount chỉ đếm dòng có IsActive = true, bỏ qua IsActive = false. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 4 dòng `IsActive=true` và 6 dòng `IsActive=false` trong `NotificationRecipients`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 4 dòng `IsActive=true` và 6 dòng `IsActive=false` trong `NotificationRecipients`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `activeRecipientCount=4` (không đếm 6 tài khoản đã ngừng active). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-ADMIN-0053 — GET /api/notifications/admin/push-status — ActiveRecipientCount khi tất cả người nhận trong DB đều đã hết hạn (IsActive = false) [NOT-ADMIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0053 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — ActiveRecipientCount khi tất cả người nhận trong DB đều đã hết hạn (IsActive = false) [NOT-ADMIN-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: ActiveRecipientCount khi tất cả người nhận trong DB đều đã hết hạn (IsActive = false). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 5 dòng `IsActive=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 5 dòng `IsActive=false`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `activeRecipientCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-ADMIN-0054 — GET /api/notifications/admin/push-status — DeviceTokens của tài khoản đã hết hạn vẫn được phản ánh trong RegisteredDeviceCount [NOT-ADMIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0054 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — DeviceTokens của tài khoản đã hết hạn vẫn được phản ánh trong RegisteredDeviceCount [NOT-ADMIN-0054] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: DeviceTokens của tài khoản đã hết hạn vẫn được phản ánh trong RegisteredDeviceCount. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; User 2003 (`IsActive=false`) vẫn còn 1 token `WEB` chưa logout. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: User 2003 (`IsActive=false`) vẫn còn 1 token `WEB` chưa logout. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `activeRecipientCount=0` nhưng `registeredDeviceCount=1, webDeviceCount=1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-ADMIN-0055 — GET /api/notifications/admin/push-status — Cập nhật tức thì sau khi thêm mới rồi xóa bớt device token [NOT-ADMIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0055 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Cập nhật tức thì sau khi thêm mới rồi xóa bớt device token [NOT-ADMIN-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Cập nhật tức thì sau khi thêm mới rồi xóa bớt device token. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; Thêm 2 WEB + 1 ANDROID -> xóa 1 WEB -> gọi `GET /admin/push-status`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: Thêm 2 WEB + 1 ANDROID -> xóa 1 WEB -> gọi `GET /admin/push-status`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `webDeviceCount=1, androidDeviceCount=1, registeredDeviceCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-ADMIN-0056 — GET /api/notifications/admin/push-status — DI khởi tạo NotificationApplicationService với pushDispatcher=null và emailDispatcher=null [NOT-ADMIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0056 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — DI khởi tạo NotificationApplicationService với pushDispatcher=null và emailDispatcher=null [NOT-ADMIN-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: DI khởi tạo NotificationApplicationService với pushDispatcher=null và emailDispatcher=null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=False, WebPush=False, Email=False; Cả 2 optional dependency truyền `null`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=False, WebPush=False, SMTP=False; Seed: Cả 2 optional dependency truyền `null`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; toán tử null-conditional trả `false` an toàn cho cả 3 cờ cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-ADMIN-0057 — GET /api/notifications/admin/push-status — Kiểm tra bất biến read-only: gọi GET /admin/push-status không sửa dữ liệu [NOT-ADMIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0057 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Kiểm tra bất biến read-only: gọi GET /admin/push-status không sửa dữ liệu [NOT-ADMIN-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Kiểm tra bất biến read-only: gọi GET /admin/push-status không sửa dữ liệu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; 2 device, 2 recipient; gọi lặp 3 lần. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: 2 device, 2 recipient; gọi lặp 3 lần. |
| 8 | **Kết quả mong đợi** | Cả 3 lần trả cùng số liệu; DB không bị ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-ADMIN-0058 — GET /api/notifications/admin/push-status — Không lộ chuỗi kết nối SMTP hay nội dung Firebase JSON trong DTO push-status [NOT-ADMIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0058 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/push-status — Không lộ chuỗi kết nối SMTP hay nội dung Firebase JSON trong DTO push-status [NOT-ADMIN-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Không lộ chuỗi kết nối SMTP hay nội dung Firebase JSON trong DTO push-status. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; Cấu hình đầy đủ secret giả lập QA. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: Cấu hình đầy đủ secret giả lập QA. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON chỉ chứa đúng 3 cờ boolean và 4 số đếm int của `AdminPushStatusDto`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-ADMIN-0059 — POST /api/notifications/admin/push-status — Sai HTTP method: POST /api/notifications/admin/push-status [NOT-ADMIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0059 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/push-status — Sai HTTP method: POST /api/notifications/admin/push-status [NOT-ADMIN-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Sai HTTP method: POST /api/notifications/admin/push-status. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; Gọi bằng POST. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: Gọi bằng POST. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-ADMIN-0060 — DELETE /api/notifications/admin/push-status — Sai HTTP method: DELETE /api/notifications/admin/push-status [NOT-ADMIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0060 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/push-status — Sai HTTP method: DELETE /api/notifications/admin/push-status [NOT-ADMIN-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh báo cáo chẩn đoán hạ tầng Push/Email cho Admin Console: Sai HTTP method: DELETE /api/notifications/admin/push-status. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FirebaseEnabled=True, WebPush=True, Email=True; Gọi bằng DELETE. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/push-status` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu 7 trường của `AdminPushStatusDto` với bảng `DeviceTokens` và `NotificationRecipients`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Config: Firebase=True, WebPush=True, SMTP=True; Seed: Gọi bằng DELETE. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAdminPushStatus; NotificationApplicationService.GetAdminPushStatusAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-ADMIN-0061 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title rỗng `""` [NOT-ADMIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0061 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title rỗng `""` [NOT-ADMIN-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Title rỗng `""`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="", message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=""`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Title is required (1-150 characters).'`; 0 thông báo tạo mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-ADMIN-0062 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title chỉ có khoảng trắng `"   "` [NOT-ADMIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0062 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title chỉ có khoảng trắng `"   "` [NOT-ADMIN-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Title chỉ có khoảng trắng `"   "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="   ", message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="   "`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request sau khi `.Trim()`; 0 gọi SignalR/FCM/SMTP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-ADMIN-0063 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title = null [NOT-ADMIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0063 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title = null [NOT-ADMIN-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Title = null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title=null, message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=null`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Title is required (1-150 characters).`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-ADMIN-0064 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Title dài đúng 1 ký tự `"A"` [NOT-ADMIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0064 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Title dài đúng 1 ký tự `"A"` [NOT-ADMIN-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên dưới hợp lệ: Title dài đúng 1 ký tự `"A"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="A", message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="A"`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Title='A'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-ADMIN-0065 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-ADMIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0065 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-ADMIN-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Title có khoảng trắng đầu/cuối được Trim trước khi lưu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="  Thông báo mùa lễ hội  ", message="Nội dung", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="  Thông báo mùa lễ hội  "`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `Title` lưu trong DB và gửi push là `'Thông báo mùa lễ hội'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-ADMIN-0066 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Title dài đúng 150 ký tự [NOT-ADMIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0066 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Title dài đúng 150 ký tự [NOT-ADMIN-0066] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên trên hợp lệ: Title dài đúng 150 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title=repeat("T", 150), message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=repeat("T", 150)`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đủ 150 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-ADMIN-0067 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 150 ký tự kèm khoảng trắng bao ngoài (154 ký tự thô -> Trim còn 150) [NOT-ADMIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0067 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 150 ký tự kèm khoảng trắng bao ngoài (154 ký tự thô -> Trim còn 150) [NOT-ADMIN-0067] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên 150 ký tự kèm khoảng trắng bao ngoài (154 ký tự thô -> Trim còn 150). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="  " + repeat("T", 150) + "  ", message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="  " + repeat("T", 150) + "  "`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK vì `.Trim()` thực hiện trước khi đo độ dài 150. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-ADMIN-0068 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Title dài 151 ký tự [NOT-ADMIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0068 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Title dài 151 ký tự [NOT-ADMIN-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Vượt biên trên: Title dài 151 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title=repeat("T", 151), message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=repeat("T", 151)`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Title is required (1-150 characters).'`; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-ADMIN-0069 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title quá dài 500 ký tự [NOT-ADMIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0069 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Title quá dài 500 ký tự [NOT-ADMIN-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Title quá dài 500 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title=repeat("T", 500), message="Nội dung hợp lệ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=repeat("T", 500)`, `message="Nội dung hợp lệ"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-ADMIN-0070 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message rỗng `""` [NOT-ADMIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0070 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message rỗng `""` [NOT-ADMIN-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message rỗng `""`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề hợp lệ", message="", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề hợp lệ"`, `message=""`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Message is required (1-1000 characters).'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-ADMIN-0071 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message chỉ có khoảng trắng và tab `" \t "` [NOT-ADMIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0071 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message chỉ có khoảng trắng và tab `" \t "` [NOT-ADMIN-0071] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message chỉ có khoảng trắng và tab `" \t "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề hợp lệ", message=" \t ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề hợp lệ"`, `message=" \t "`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; 0 thông báo phát đi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-ADMIN-0072 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message = null [NOT-ADMIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0072 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message = null [NOT-ADMIN-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message = null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề hợp lệ", message=null, audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề hợp lệ"`, `message=null`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-ADMIN-0073 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Message dài đúng 1 ký tự [NOT-ADMIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0073 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên dưới hợp lệ: Message dài đúng 1 ký tự [NOT-ADMIN-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên dưới hợp lệ: Message dài đúng 1 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề hợp lệ", message="X", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề hợp lệ"`, `message="X"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Message='X'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-ADMIN-0074 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message có khoảng trắng bao ngoài được Trim sạch [NOT-ADMIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0074 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message có khoảng trắng bao ngoài được Trim sạch [NOT-ADMIN-0074] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message có khoảng trắng bao ngoài được Trim sạch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="  Nội dung chính  ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="  Nội dung chính  "`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `'Nội dung chính'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-ADMIN-0075 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message nhiều dòng chứa ký tự xuống dòng `\n` [NOT-ADMIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0075 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message nhiều dòng chứa ký tự xuống dòng `\n` [NOT-ADMIN-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message nhiều dòng chứa ký tự xuống dòng `\n`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Dòng 1\nDòng 2", audience="ALL", targetUrl="/announcements", sendEmail=true. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Dòng 1\nDòng 2"`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=True`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; in-app giữ `\n`, còn email HTML chuyển `\n` thành `<br/>` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-ADMIN-0076 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Message dài đúng 1000 ký tự [NOT-ADMIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0076 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên trên hợp lệ: Message dài đúng 1000 ký tự [NOT-ADMIN-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên trên hợp lệ: Message dài đúng 1000 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message=repeat("M", 1000), audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message=repeat("M", 1000)`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đủ 1000 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-ADMIN-0077 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 1000 ký tự kèm khoảng trắng bao ngoài (Trim còn 1000) [NOT-ADMIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0077 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Biên 1000 ký tự kèm khoảng trắng bao ngoài (Trim còn 1000) [NOT-ADMIN-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Biên 1000 ký tự kèm khoảng trắng bao ngoài (Trim còn 1000). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message=" " + repeat("M", 1000) + " ", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message=" " + repeat("M", 1000) + " "`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-ADMIN-0078 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Message dài 1001 ký tự [NOT-ADMIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0078 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Vượt biên trên: Message dài 1001 ký tự [NOT-ADMIN-0078] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Vượt biên trên: Message dài 1001 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message=repeat("M", 1001), audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message=repeat("M", 1001)`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Message is required (1-1000 characters).'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-ADMIN-0079 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message quá dài 3000 ký tự [NOT-ADMIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0079 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Message quá dài 3000 ký tự [NOT-ADMIN-0079] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Message quá dài 3000 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message=repeat("M", 3000), audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message=repeat("M", 3000)`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-ADMIN-0080 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Cả Title và Message đều bỏ trống -> ưu tiên báo lỗi Title trước [NOT-ADMIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0080 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Cả Title và Message đều bỏ trống -> ưu tiên báo lỗi Title trước [NOT-ADMIN-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Cả Title và Message đều bỏ trống -> ưu tiên báo lỗi Title trước. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="", message="", audience="ALL", targetUrl="/announcements", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title=""`, `message=""`, `audience="ALL"`, `targetUrl="/announcements"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; trả lỗi kiểm tra đầu tiên `'Title is required (1-150 characters).'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-ADMIN-0081 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl = null -> gán mặc định `/announcements` [NOT-ADMIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0081 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl = null -> gán mặc định `/announcements` [NOT-ADMIN-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl = null -> gán mặc định `/announcements`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl=null, sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl=null`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; bản ghi `Notifications.TargetUrl` lưu `'/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-ADMIN-0082 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl rỗng `""` -> gán mặc định `/announcements` [NOT-ADMIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0082 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl rỗng `""` -> gán mặc định `/announcements` [NOT-ADMIN-0082] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl rỗng `""` -> gán mặc định `/announcements`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl=""`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TargetUrl == '/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-ADMIN-0083 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl chỉ có khoảng trắng `"   "` -> gán mặc định `/announcements` [NOT-ADMIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0083 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl chỉ có khoảng trắng `"   "` -> gán mặc định `/announcements` [NOT-ADMIN-0083] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl chỉ có khoảng trắng `"   "` -> gán mặc định `/announcements`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="   ", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="   "`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TargetUrl == '/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-ADMIN-0084 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ gốc `"/"` [NOT-ADMIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0084 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ gốc `"/"` [NOT-ADMIN-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl đường dẫn nội bộ gốc `"/"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="/", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="/"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TargetUrl == '/'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-ADMIN-0085 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ sâu kèm query `"/recipes/501?tab=reviews"` [NOT-ADMIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0085 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl đường dẫn nội bộ sâu kèm query `"/recipes/501?tab=reviews"` [NOT-ADMIN-0085] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl đường dẫn nội bộ sâu kèm query `"/recipes/501?tab=reviews"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="/recipes/501?tab=reviews", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="/recipes/501?tab=reviews"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; bảo toàn nguyên vẹn đường dẫn và query string. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-ADMIN-0086 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl nội bộ có khoảng trắng bao ngoài `"  /contests/3001  "` -> Trim hợp lệ [NOT-ADMIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0086 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl nội bộ có khoảng trắng bao ngoài `"  /contests/3001  "` -> Trim hợp lệ [NOT-ADMIN-0086] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl nội bộ có khoảng trắng bao ngoài `"  /contests/3001  "` -> Trim hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="  /contests/3001  ", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="  /contests/3001  "`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `'/contests/3001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-ADMIN-0087 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS hợp lệ `"https://jamesthew.example.com/gala"` [NOT-ADMIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0087 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS hợp lệ `"https://jamesthew.example.com/gala"` [NOT-ADMIN-0087] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl tuyệt đối HTTPS hợp lệ `"https://jamesthew.example.com/gala"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="https://jamesthew.example.com/gala", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="https://jamesthew.example.com/gala"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chấp nhận link ngoài dùng giao thức `https://`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-ADMIN-0088 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS viết hoa scheme `"HTTPS://jamesthew.example.com/event"` [NOT-ADMIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0088 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: TargetUrl tuyệt đối HTTPS viết hoa scheme `"HTTPS://jamesthew.example.com/event"` [NOT-ADMIN-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: TargetUrl tuyệt đối HTTPS viết hoa scheme `"HTTPS://jamesthew.example.com/event"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="HTTPS://jamesthew.example.com/event", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="HTTPS://jamesthew.example.com/event"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `Uri.TryCreate` chuẩn hóa scheme thành `https://`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-ADMIN-0089 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl protocol-relative `"//evil.example.test"` [NOT-ADMIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0089 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl protocol-relative `"//evil.example.test"` [NOT-ADMIN-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn Open-Redirect: TargetUrl protocol-relative `"//evil.example.test"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="//evil.example.test", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="//evil.example.test"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message="TargetUrl must be a relative path starting with '/' or an https:// URL."`; 0 bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-ADMIN-0090 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl `"///evil.example.test"`? (kiểm tra `StartsWith("//")`) [NOT-ADMIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0090 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn Open-Redirect: TargetUrl `"///evil.example.test"`? (kiểm tra `StartsWith("//")`) [NOT-ADMIN-0090] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn Open-Redirect: TargetUrl `"///evil.example.test"`? (kiểm tra `StartsWith("//")`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="///evil.example.test", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="///evil.example.test"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request do bắt đầu bằng `'//'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-ADMIN-0091 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL: `"javascript:alert(document.cookie)"` [NOT-ADMIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0091 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL: `"javascript:alert(document.cookie)"` [NOT-ADMIN-0091] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn XSS qua URL: `"javascript:alert(document.cookie)"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="javascript:alert(document.cookie)", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="javascript:alert(document.cookie)"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; từ chối hoàn toàn scheme `javascript:`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-ADMIN-0092 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL có khoảng trắng đầu: `"  javascript:alert(1)  "` [NOT-ADMIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0092 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn XSS qua URL có khoảng trắng đầu: `"  javascript:alert(1)  "` [NOT-ADMIN-0092] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn XSS qua URL có khoảng trắng đầu: `"  javascript:alert(1)  "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="  javascript:alert(1)  ", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="  javascript:alert(1)  "`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request sau khi Trim. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-ADMIN-0093 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `data:text/html,<script>alert(1)</script>` [NOT-ADMIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0093 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `data:text/html,<script>alert(1)</script>` [NOT-ADMIN-0093] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn scheme `data:text/html,<script>alert(1)</script>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="data:text/html,<script>alert(1)</script>", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="data:text/html,<script>alert(1)</script>"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; không gửi thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-ADMIN-0094 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `vbscript:msgbox(1)` [NOT-ADMIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0094 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `vbscript:msgbox(1)` [NOT-ADMIN-0094] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn scheme `vbscript:msgbox(1)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="vbscript:msgbox(1)", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="vbscript:msgbox(1)"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-ADMIN-0095 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn URL ngoài không mã hóa `"http://jamesthew.example.com/promo"` [NOT-ADMIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0095 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn URL ngoài không mã hóa `"http://jamesthew.example.com/promo"` [NOT-ADMIN-0095] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn URL ngoài không mã hóa `"http://jamesthew.example.com/promo"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="http://jamesthew.example.com/promo", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="http://jamesthew.example.com/promo"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; bắt buộc `https://` đối với URL tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-ADMIN-0096 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `ftp://files.example.test/menu.pdf` [NOT-ADMIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0096 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `ftp://files.example.test/menu.pdf` [NOT-ADMIN-0096] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn scheme `ftp://files.example.test/menu.pdf`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="ftp://files.example.test/menu.pdf", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="ftp://files.example.test/menu.pdf"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-ADMIN-0097 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn tương đối thiếu dấu gạch chéo đầu `"recipes/501"` [NOT-ADMIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0097 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn tương đối thiếu dấu gạch chéo đầu `"recipes/501"` [NOT-ADMIN-0097] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn đường dẫn tương đối thiếu dấu gạch chéo đầu `"recipes/501"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="recipes/501", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="recipes/501"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-ADMIN-0098 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn dùng dấu gạch ngược Windows `"\\evil.test\share"` [NOT-ADMIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0098 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn đường dẫn dùng dấu gạch ngược Windows `"\\evil.test\share"` [NOT-ADMIN-0098] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn đường dẫn dùng dấu gạch ngược Windows `"\\evil.test\share"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="\\\\evil.test\\share", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="\\\\evil.test\\share"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-ADMIN-0099 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `mailto:concierge@example.test` [NOT-ADMIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0099 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn scheme `mailto:concierge@example.test` [NOT-ADMIN-0099] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn scheme `mailto:concierge@example.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="mailto:concierge@example.test", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="mailto:concierge@example.test"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-ADMIN-0100 — POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn chuỗi URL gãy cú pháp `"https://"` không có host [NOT-ADMIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0100 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Validate dữ liệu & URL: Chặn chuỗi URL gãy cú pháp `"https://"` không có host [NOT-ADMIN-0100] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra biên đầu vào và bảo mật `TargetUrl` của Admin Broadcast khi: Chặn chuỗi URL gãy cú pháp `"https://"` không có host. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 active VIP recipient (`UserId=2001, Email='vip@example.test', Role='MEMBER', SubscriptionEndUtc=+30d, IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: title="Tiêu đề", message="Nội dung", audience="ALL", targetUrl="https://", sendEmail=false. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `Notifications` được tạo và giá trị cột `Title`/`Message`/`TargetUrl`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Input: `title="Tiêu đề"`, `message="Nội dung"`, `audience="ALL"`, `targetUrl="https://"`, `sendEmail=False`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request do `Uri.TryCreate` trả `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.BroadcastFromAdmin; NotificationApplicationService.BroadcastFromAdminAsync/NormalizeTargetUrl. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-ADMIN-0101 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' gửi tới tất cả Recipient đang active cộng thêm user chỉ có DeviceToken [NOT-ADMIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0101 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' gửi tới tất cả Recipient đang active cộng thêm user chỉ có DeviceToken [NOT-ADMIN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'ALL' gửi tới tất cả Recipient đang active cộng thêm user chỉ có DeviceToken. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed: User 1 (VIP active), User 2 (FREE active), User 3 (MEMBER IsActive=false), User 4 (chỉ có trong DeviceTokens). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Seed: User 1 (VIP active), User 2 (FREE active), User 3 (MEMBER IsActive=false), User 4 (chỉ có trong DeviceTokens). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=3` (User 1, 2, 4); User 3 (`IsActive=false` và không có device token) không nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-ADMIN-0102 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' khử trùng lặp khi User 1 vừa có trong Recipients vừa có 3 dòng trong DeviceTokens [NOT-ADMIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0102 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'ALL' khử trùng lặp khi User 1 vừa có trong Recipients vừa có 3 dòng trong DeviceTokens [NOT-ADMIN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'ALL' khử trùng lặp khi User 1 vừa có trong Recipients vừa có 3 dòng trong DeviceTokens. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 có mặt ở cả `NotificationRecipients` và 3 dòng `DeviceTokens`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: User 1 có mặt ở cả `NotificationRecipients` và 3 dòng `DeviceTokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (chỉ tạo đúng 1 dòng `NotificationRecord` cho User 1, không tạo 4 dòng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-ADMIN-0103 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' chỉ gửi cho MEMBER còn hạn (`IsActive && Role=='MEMBER' && SubscriptionEndUtc > now`) [NOT-ADMIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0103 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' chỉ gửi cho MEMBER còn hạn (`IsActive && Role=='MEMBER' && SubscriptionEndUtc > now`) [NOT-ADMIN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'VIP' chỉ gửi cho MEMBER còn hạn (`IsActive && Role=='MEMBER' && SubscriptionEndUtc > now`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed: User 1 (VIP +10d, active), User 2 (FREE, active), User 3 (ADMIN, active), User 4 (CHEF, active), User 5 (MEMBER -1d nhưng IsActive còn true). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: Seed: User 1 (VIP +10d, active), User 2 (FREE, active), User 3 (ADMIN, active), User 4 (CHEF, active), User 5 (MEMBER -1d nhưng IsActive còn true). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (chỉ đúng User 1 nhận thông báo). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-ADMIN-0104 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == null [NOT-ADMIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0104 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == null [NOT-ADMIN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 (`Role='MEMBER', IsActive=true, SubscriptionEndUtc=null`), User 2 (VIP +5d). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: User 1 (`Role='MEMBER', IsActive=true, SubscriptionEndUtc=null`), User 2 (VIP +5d). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (chỉ User 2 nhận). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-ADMIN-0105 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == UtcNow đúng biên giây hiện tại [NOT-ADMIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0105 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == UtcNow đúng biên giây hiện tại [NOT-ADMIN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'VIP' loại trừ MEMBER có SubscriptionEndUtc == UtcNow đúng biên giây hiện tại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 (`SubscriptionEndUtc == now`), User 2 (`SubscriptionEndUtc == now + 1m`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: User 1 (`SubscriptionEndUtc == now`), User 2 (`SubscriptionEndUtc == now + 1m`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; điều kiện `> now` loại User 1 vừa chạm mốc hết hạn, chỉ gửi cho User 2 (`recipientCount=1`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-ADMIN-0106 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' không kéo theo user chỉ có DeviceToken như 'ALL' [NOT-ADMIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0106 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'VIP' không kéo theo user chỉ có DeviceToken như 'ALL' [NOT-ADMIN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'VIP' không kéo theo user chỉ có DeviceToken như 'ALL'. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 (VIP +10d), User 4 (chỉ có DeviceToken, không có gói VIP). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: User 1 (VIP +10d), User 4 (chỉ có DeviceToken, không có gói VIP). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (User 4 không lọt vào nhóm VIP). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-ADMIN-0107 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'FREE' gửi cho các Recipient active không thuộc nhóm VIP hiện hành [NOT-ADMIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0107 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = 'FREE' gửi cho các Recipient active không thuộc nhóm VIP hiện hành [NOT-ADMIN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = 'FREE' gửi cho các Recipient active không thuộc nhóm VIP hiện hành. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed: User 1 (VIP +10d, active), User 2 (`Role='FREE', IsActive=true`), User 3 (`Role='MEMBER', SubscriptionEndUtc=-2d, IsActive=true`), User 4 (`IsActive=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: Seed: User 1 (VIP +10d, active), User 2 (`Role='FREE', IsActive=true`), User 3 (`Role='MEMBER', SubscriptionEndUtc=-2d, IsActive=true`), User 4 (`IsActive=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2` (User 2 và User 3), loại VIP User 1 và loại tài khoản `IsActive=false` User 4. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-ADMIN-0108 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường kèm khoảng trắng `'  vip  '` được chuẩn hóa thành `'VIP'` [NOT-ADMIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0108 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường kèm khoảng trắng `'  vip  '` được chuẩn hóa thành `'VIP'` [NOT-ADMIN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience chữ thường kèm khoảng trắng `'  vip  '` được chuẩn hóa thành `'VIP'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 VIP active (User 1) và 1 FREE active (User 2). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="  vip  " cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"  vip  "`; Điều kiện dữ liệu: Seed 1 VIP active (User 1) và 1 FREE active (User 2). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (gửi đúng cho User 1). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-ADMIN-0109 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'free'` được chuẩn hóa thành `'FREE'` [NOT-ADMIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0109 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'free'` được chuẩn hóa thành `'FREE'` [NOT-ADMIN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience chữ thường `'free'` được chuẩn hóa thành `'FREE'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 VIP active và 2 FREE active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="free" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"free"`; Điều kiện dữ liệu: Seed 1 VIP active và 2 FREE active. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-ADMIN-0110 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'all'` được chuẩn hóa thành `'ALL'` [NOT-ADMIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0110 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience chữ thường `'all'` được chuẩn hóa thành `'ALL'` [NOT-ADMIN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience chữ thường `'all'` được chuẩn hóa thành `'ALL'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="all" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"all"`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-ADMIN-0111 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0111 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience = null -> mặc định `'ALL'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience=null cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `null`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `(request.Audience ?? "ALL")` gửi cho cả 2 người nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-ADMIN-0112 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience rỗng `""` -> trả lỗi 400 [NOT-ADMIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0112 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience rỗng `""` -> trả lỗi 400 [NOT-ADMIN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience rỗng `""` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `""`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Audience must be ALL, VIP, or FREE.'`; 0 thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-ADMIN-0113 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience khoảng trắng `"   "` -> trả lỗi 400 [NOT-ADMIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0113 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience khoảng trắng `"   "` -> trả lỗi 400 [NOT-ADMIN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience khoảng trắng `"   "` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="   " cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"   "`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Audience must be ALL, VIP, or FREE.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-ADMIN-0114 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'MEMBER'` -> trả lỗi 400 [NOT-ADMIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0114 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'MEMBER'` -> trả lỗi 400 [NOT-ADMIN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience không hợp lệ `'MEMBER'` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="MEMBER" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"MEMBER"`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; chỉ chấp nhận `ALL`, `VIP`, `FREE`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-ADMIN-0115 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'ADMIN'` -> trả lỗi 400 [NOT-ADMIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0115 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'ADMIN'` -> trả lỗi 400 [NOT-ADMIN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience không hợp lệ `'ADMIN'` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 Admin. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ADMIN" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ADMIN"`; Điều kiện dữ liệu: Seed 1 Admin. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-ADMIN-0116 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'CHEF'` -> trả lỗi 400 [NOT-ADMIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0116 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'CHEF'` -> trả lỗi 400 [NOT-ADMIN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience không hợp lệ `'CHEF'` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 Chef. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="CHEF" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"CHEF"`; Điều kiện dữ liệu: Seed 1 Chef. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-ADMIN-0117 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'GUEST'` -> trả lỗi 400 [NOT-ADMIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0117 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Audience không hợp lệ `'GUEST'` -> trả lỗi 400 [NOT-ADMIN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Audience không hợp lệ `'GUEST'` -> trả lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="GUEST" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"GUEST"`; Điều kiện dữ liệu: Seed 2 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-ADMIN-0118 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='VIP' -> trả lỗi 400 không phát lệnh rỗng [NOT-ADMIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0118 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='VIP' -> trả lỗi 400 không phát lệnh rỗng [NOT-ADMIN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='VIP' -> trả lỗi 400 không phát lệnh rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có 3 tài khoản FREE, 0 VIP. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: DB chỉ có 3 tài khoản FREE, 0 VIP. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='No eligible recipients found for the selected audience.'`; 0 dòng Notifications. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-ADMIN-0119 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='FREE' (toàn bộ hệ thống đều là VIP còn hạn) [NOT-ADMIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0119 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='FREE' (toàn bộ hệ thống đều là VIP còn hạn) [NOT-ADMIN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Không tìm thấy người nhận đủ điều kiện cho Audience='FREE' (toàn bộ hệ thống đều là VIP còn hạn). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có 2 tài khoản VIP còn hạn. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: DB chỉ có 2 tài khoản VIP còn hạn. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `No eligible recipients found for the selected audience.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-ADMIN-0120 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận cho Audience='ALL' (DB rỗng cả Recipients lẫn DeviceTokens) [NOT-ADMIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0120 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Không tìm thấy người nhận cho Audience='ALL' (DB rỗng cả Recipients lẫn DeviceTokens) [NOT-ADMIN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Không tìm thấy người nhận cho Audience='ALL' (DB rỗng cả Recipients lẫn DeviceTokens). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng hoàn toàn. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: DB rỗng hoàn toàn. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `No eligible recipients found for the selected audience.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-ADMIN-0121 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mặc định `SendEmail` trong DTO là `true` khi client không truyền cờ `sendEmail` [NOT-ADMIN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0121 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mặc định `SendEmail` trong DTO là `true` khi client không truyền cờ `sendEmail` [NOT-ADMIN-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Mặc định `SendEmail` trong DTO là `true` khi client không truyền cờ `sendEmail`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: JSON bỏ trường `sendEmail`; SMTP bật; 2 VIP có email hợp lệ. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: JSON bỏ trường `sendEmail`; SMTP bật; 2 VIP có email hợp lệ. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `emailEnabled=true, emailsSentCount=2`, SMTP spy ghi nhận đúng 2 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-ADMIN-0122 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: false` khi SMTP đang bật -> không gửi bất kỳ email nào [NOT-ADMIN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0122 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: false` khi SMTP đang bật -> không gửi bất kỳ email nào [NOT-ADMIN-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Truyền `sendEmail: false` khi SMTP đang bật -> không gửi bất kỳ email nào. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `sendEmail=false`; SMTP bật; 2 VIP. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `sendEmail=false`; SMTP bật; 2 VIP. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; in-app + SignalR + FCM vẫn gửi cho 2 VIP, nhưng `emailEnabled=true, emailsSentCount=0` và SMTP call count = 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-ADMIN-0123 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: true` nhưng SMTP chưa cấu hình -> vẫn gửi in-app/SignalR/FCM thành công [NOT-ADMIN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0123 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Truyền `sendEmail: true` nhưng SMTP chưa cấu hình -> vẫn gửi in-app/SignalR/FCM thành công [NOT-ADMIN-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Truyền `sendEmail: true` nhưng SMTP chưa cấu hình -> vẫn gửi in-app/SignalR/FCM thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `sendEmail=true`; SMTP tắt (`IsConfigured=false`); 2 VIP. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `sendEmail=true`; SMTP tắt (`IsConfigured=false`); 2 VIP. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2, emailEnabled=false, emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-ADMIN-0124 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khử trùng địa chỉ email khi 2 UserId có cùng Email trong NotificationRecipients [NOT-ADMIN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0124 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khử trùng địa chỉ email khi 2 UserId có cùng Email trong NotificationRecipients [NOT-ADMIN-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Khử trùng địa chỉ email khi 2 UserId có cùng Email trong NotificationRecipients. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 và User 2 cùng khai báo `shared@example.test`; `sendEmail=true`, SMTP bật. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: User 1 và User 2 cùng khai báo `shared@example.test`; `sendEmail=true`, SMTP bật. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2` (2 hộp thư in-app), nhưng `.Distinct()` trên email giúp `emailsSentCount=1` (không spam 2 mail trùng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-ADMIN-0125 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Bỏ qua an toàn các Recipient có Email rỗng/khoảng trắng khi gửi kèm Email [NOT-ADMIN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0125 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Bỏ qua an toàn các Recipient có Email rỗng/khoảng trắng khi gửi kèm Email [NOT-ADMIN-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Bỏ qua an toàn các Recipient có Email rỗng/khoảng trắng khi gửi kèm Email. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 có `vip@example.test`, User 4 chỉ có trong `DeviceTokens` (không có email trong `Recipients`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: User 1 có `vip@example.test`, User 4 chỉ có trong `DeviceTokens` (không có email trong `Recipients`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`, `emailsSentCount=1` (chỉ gửi mail cho User 1). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-ADMIN-0126 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Một phần email gửi lỗi qua SMTP (1/3 địa chỉ bị SMTP từ chối) không làm hỏng kết quả broadcast [NOT-ADMIN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0126 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Một phần email gửi lỗi qua SMTP (1/3 địa chỉ bị SMTP từ chối) không làm hỏng kết quả broadcast [NOT-ADMIN-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Một phần email gửi lỗi qua SMTP (1/3 địa chỉ bị SMTP từ chối) không làm hỏng kết quả broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 người nhận có email; stub `SendGenericNotificationAsync` trả `false` cho người thứ 2. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: 3 người nhận có email; stub `SendGenericNotificationAsync` trả `false` cho người thứ 2. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 3 người vẫn có thông báo in-app/SignalR/FCM, `emailsSentCount=2` phản ánh đúng số mail thực sự thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-ADMIN-0127 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mã hóa HTML chống XSS trong nội dung Email gửi từ Admin Broadcast [NOT-ADMIN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0127 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Mã hóa HTML chống XSS trong nội dung Email gửi từ Admin Broadcast [NOT-ADMIN-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Mã hóa HTML chống XSS trong nội dung Email gửi từ Admin Broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `title='<b>Sale</b> <script>x</script>'`, `message='Line1\n<img onerror=1>'`, `sendEmail=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `title='<b>Sale</b> <script>x</script>'`, `message='Line1\n<img onerror=1>'`, `sendEmail=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; nội dung HTML gửi tới SMTP đã qua `WebUtility.HtmlEncode`, thẻ `<script>` bị escape thành `&lt;script&gt;` và `\n` thành `<br/>`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-ADMIN-0128 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo realtime SignalR `notificationReceived` tới đúng từng group `userId.ToString()` [NOT-ADMIN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0128 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo realtime SignalR `notificationReceived` tới đúng từng group `userId.ToString()` [NOT-ADMIN-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Phát thông báo realtime SignalR `notificationReceived` tới đúng từng group `userId.ToString()`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 101 và User 202 đủ điều kiện nhận broadcast. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: User 101 và User 202 đủ điều kiện nhận broadcast. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `IHubContext<NotificationsHub>` gọi `Clients.Group('101')` và `Clients.Group('202')` với sự kiện `notificationReceived`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-ADMIN-0129 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo FCM push tới toàn bộ thiết bị của tập người nhận broadcast [NOT-ADMIN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0129 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Phát thông báo FCM push tới toàn bộ thiết bị của tập người nhận broadcast [NOT-ADMIN-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Phát thông báo FCM push tới toàn bộ thiết bị của tập người nhận broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 (VIP) có 2 thiết bị, User 2 (VIP) có 1 thiết bị, User 3 (FREE) có 1 thiết bị. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: User 1 (VIP) có 2 thiết bị, User 2 (VIP) có 1 thiết bị, User 3 (FREE) có 1 thiết bị. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; FCM transport chỉ gửi tới 3 token của User 1 và User 2, không gửi tới token của User 3. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-ADMIN-0130 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Định dạng khóa `EventKey` của broadcast dùng GUID mới cho phép gửi 2 thông báo cùng nội dung liên tiếp [NOT-ADMIN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0130 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Định dạng khóa `EventKey` của broadcast dùng GUID mới cho phép gửi 2 thông báo cùng nội dung liên tiếp [NOT-ADMIN-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Định dạng khóa `EventKey` của broadcast dùng GUID mới cho phép gửi 2 thông báo cùng nội dung liên tiếp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Admin gửi cùng payload `'Flash Sale'` 2 lần liên tiếp cho User 1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: Admin gửi cùng payload `'Flash Sale'` 2 lần liên tiếp cho User 1. |
| 8 | **Kết quả mong đợi** | Cả 2 lần đều trả HTTP 200 OK; `EventKey='admin.broadcast:{guid}:user:1'` sinh GUID độc lập nên User 1 nhận đủ cả 2 thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. NOT-ADMIN-0131 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra các trường phản hồi trong `AdminBroadcastNotificationResultDto` [NOT-ADMIN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0131 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra các trường phản hồi trong `AdminBroadcastNotificationResultDto` [NOT-ADMIN-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Kiểm tra các trường phản hồi trong `AdminBroadcastNotificationResultDto`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Firebase bật, SMTP bật, 2 VIP recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: Firebase bật, SMTP bật, 2 VIP recipients. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` có `recipientCount=2`, `firebasePushEnabled=true`, `emailEnabled=true`, `emailsSentCount=2`, `sentAtUtc` hợp lệ, `message='Notification sent to 2 recipient(s).'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. NOT-ADMIN-0132 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Trường `Category` tùy chọn trong request (`'PROMO'`, `'SYSTEM'`, `null`) không gây lỗi xử lý [NOT-ADMIN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0132 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Trường `Category` tùy chọn trong request (`'PROMO'`, `'SYSTEM'`, `null`) không gây lỗi xử lý [NOT-ADMIN-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Trường `Category` tùy chọn trong request (`'PROMO'`, `'SYSTEM'`, `null`) không gây lỗi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi `category='CULINARY_EVENT'` cùng payload hợp lệ. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Gửi `category='CULINARY_EVENT'` cùng payload hợp lệ. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; request bind thành công và gửi đủ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. NOT-ADMIN-0133 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tất cả bản ghi tạo từ broadcast đều khởi tạo `IsRead = false` [NOT-ADMIN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0133 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tất cả bản ghi tạo từ broadcast đều khởi tạo `IsRead = false` [NOT-ADMIN-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Tất cả bản ghi tạo từ broadcast đều khởi tạo `IsRead = false`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 người nhận active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: 3 người nhận active. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 3 dòng mới trong `Notifications` có `IsRead == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. NOT-ADMIN-0134 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast quy mô lớn tới 600 người nhận trong một lệnh gọi [NOT-ADMIN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0134 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast quy mô lớn tới 600 người nhận trong một lệnh gọi [NOT-ADMIN-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Broadcast quy mô lớn tới 600 người nhận trong một lệnh gọi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 600 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Seed 600 active recipients. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=600`, lưu đủ 600 dòng không lỗi giới hạn tham số SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. NOT-ADMIN-0135 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` nhưng vẫn còn DeviceToken trên máy -> vẫn nhận khi `Audience='ALL'` [NOT-ADMIN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0135 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` nhưng vẫn còn DeviceToken trên máy -> vẫn nhận khi `Audience='ALL'` [NOT-ADMIN-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: User có `IsActive=false` nhưng vẫn còn DeviceToken trên máy -> vẫn nhận khi `Audience='ALL'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 3 (`IsActive=false` trong Recipients) nhưng có 1 dòng trong `DeviceTokens`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: User 3 (`IsActive=false` trong Recipients) nhưng có 1 dòng trong `DeviceTokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; nhờ `.Union(deviceUserIds)` của nhánh `ALL`, User 3 vẫn nhận được thông báo quảng bá chung. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. NOT-ADMIN-0136 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` và còn DeviceToken -> KHÔNG nhận khi `Audience='FREE'` [NOT-ADMIN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0136 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: User có `IsActive=false` và còn DeviceToken -> KHÔNG nhận khi `Audience='FREE'` [NOT-ADMIN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: User có `IsActive=false` và còn DeviceToken -> KHÔNG nhận khi `Audience='FREE'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 3 (`IsActive=false`) có 1 dòng `DeviceTokens`; User 2 (`IsActive=true, Role='FREE'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: User 3 (`IsActive=false`) có 1 dòng `DeviceTokens`; User 2 (`IsActive=true, Role='FREE'`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (chỉ User 2 nhận; nhánh `FREE` không union `DeviceTokens`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. NOT-ADMIN-0137 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='ADMIN'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0137 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='ADMIN'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Tài khoản `Role='ADMIN'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Admin 9001 (`Role='ADMIN', IsActive=true, SubscriptionEndUtc=null`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: Admin 9001 (`Role='ADMIN', IsActive=true, SubscriptionEndUtc=null`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; Admin không phải `MEMBER` có gói trả phí nên thuộc tập `!(Role=='MEMBER' && End>now)` của `FREE`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. NOT-ADMIN-0138 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='CHEF'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0138 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Tài khoản `Role='CHEF'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'` [NOT-ADMIN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Tài khoản `Role='CHEF'` có `IsActive=true` được bao gồm trong `Audience='FREE'` và `'ALL'`, loại khỏi `'VIP'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Chef 2004 (`Role='CHEF', IsActive=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: Chef 2004 (`Role='CHEF', IsActive=true`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; Chef nhận ở nhánh `FREE` và `ALL`, không nhận ở `VIP`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. NOT-ADMIN-0139 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Member có `Role='MEMBER'`, `IsActive=true`, `SubscriptionEndUtc=+30d` bị loại hoàn toàn khỏi `Audience='FREE'` [NOT-ADMIN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0139 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Member có `Role='MEMBER'`, `IsActive=true`, `SubscriptionEndUtc=+30d` bị loại hoàn toàn khỏi `Audience='FREE'` [NOT-ADMIN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Member có `Role='MEMBER'`, `IsActive=true`, `SubscriptionEndUtc=+30d` bị loại hoàn toàn khỏi `Audience='FREE'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 1 (VIP +30d) và User 2 (FREE). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="FREE" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"FREE"`; Điều kiện dữ liệu: User 1 (VIP +30d) và User 2 (FREE). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1` (User 1 VIP không bị làm phiền bởi thông báo upsell dành cho `FREE`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. NOT-ADMIN-0140 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` mặc định truyền đúng `'/announcements'` xuống cả Email template lẫn FCM data [NOT-ADMIN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0140 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` mặc định truyền đúng `'/announcements'` xuống cả Email template lẫn FCM data [NOT-ADMIN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Broadcast với `TargetUrl` mặc định truyền đúng `'/announcements'` xuống cả Email template lẫn FCM data. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `targetUrl=null, sendEmail=true`, User 1 VIP có email + FCM token. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `targetUrl=null, sendEmail=true`, User 1 VIP có email + FCM token. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả DB `TargetUrl`, FCM `Data['targetUrl']` và nội dung email đều hiển thị `'/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. NOT-ADMIN-0141 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` tương đối `'/recipes/88'` truyền đồng bộ qua In-App, SignalR, FCM và Email [NOT-ADMIN-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0141 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` tương đối `'/recipes/88'` truyền đồng bộ qua In-App, SignalR, FCM và Email [NOT-ADMIN-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Broadcast với `TargetUrl` tương đối `'/recipes/88'` truyền đồng bộ qua In-App, SignalR, FCM và Email. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `targetUrl='/recipes/88', sendEmail=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `targetUrl='/recipes/88', sendEmail=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 4 kênh nhận đồng nhất `'/recipes/88'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. NOT-ADMIN-0142 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` HTTPS ngoài truyền đồng bộ qua cả 4 kênh [NOT-ADMIN-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0142 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast với `TargetUrl` HTTPS ngoài truyền đồng bộ qua cả 4 kênh [NOT-ADMIN-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Broadcast với `TargetUrl` HTTPS ngoài truyền đồng bộ qua cả 4 kênh. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `targetUrl='https://jamesthew.example.com/live', sendEmail=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `targetUrl='https://jamesthew.example.com/live', sendEmail=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 4 kênh nhận đúng URL HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. NOT-ADMIN-0143 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Payload JSON sai cú pháp gửi vào `/admin/broadcast` [NOT-ADMIN-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0143 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Payload JSON sai cú pháp gửi vào `/admin/broadcast` [NOT-ADMIN-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Payload JSON sai cú pháp gửi vào `/admin/broadcast`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Raw body `{"title":"Broken`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Raw body `{"title":"Broken`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request từ model binder; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. NOT-ADMIN-0144 — GET /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: GET /api/notifications/admin/broadcast [NOT-ADMIN-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0144 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: GET /api/notifications/admin/broadcast [NOT-ADMIN-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Sai HTTP method: GET /api/notifications/admin/broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi bằng GET. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Gửi bằng GET. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. NOT-ADMIN-0145 — PUT /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: PUT /api/notifications/admin/broadcast [NOT-ADMIN-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0145 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: PUT /api/notifications/admin/broadcast [NOT-ADMIN-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Sai HTTP method: PUT /api/notifications/admin/broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi bằng PUT. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Gửi bằng PUT. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. NOT-ADMIN-0146 — DELETE /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: DELETE /api/notifications/admin/broadcast [NOT-ADMIN-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0146 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Sai HTTP method: DELETE /api/notifications/admin/broadcast [NOT-ADMIN-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Sai HTTP method: DELETE /api/notifications/admin/broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi bằng DELETE. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/broadcast` với dữ liệu: audience="ALL" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"ALL"`; Điều kiện dữ liệu: Gửi bằng DELETE. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. NOT-ADMIN-0147 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra mốc thời gian `SentAtUtc` khớp với `CreatedAt` của các bản ghi `NotificationRecord` vừa tạo [NOT-ADMIN-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0147 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Kiểm tra mốc thời gian `SentAtUtc` khớp với `CreatedAt` của các bản ghi `NotificationRecord` vừa tạo [NOT-ADMIN-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Kiểm tra mốc thời gian `SentAtUtc` khớp với `CreatedAt` của các bản ghi `NotificationRecord` vừa tạo. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 VIP active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: 1 VIP active. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `result.Data.SentAtUtc == dbRecord.CreatedAt`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. NOT-ADMIN-0148 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast chứa ký tự tiếng Việt Unicode trong Title/Message hiển thị đúng trên cả 4 kênh [NOT-ADMIN-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0148 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Broadcast chứa ký tự tiếng Việt Unicode trong Title/Message hiển thị đúng trên cả 4 kênh [NOT-ADMIN-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Broadcast chứa ký tự tiếng Việt Unicode trong Title/Message hiển thị đúng trên cả 4 kênh. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: `title='Thực đơn Trứng Cá Tầm'`, `message='Ưu đãi đặc biệt tối thứ Sáu'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: `title='Thực đơn Trứng Cá Tầm'`, `message='Ưu đãi đặc biệt tối thứ Sáu'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chuỗi tiếng Việt không bị lỗi font/encoding ở DB, SignalR, FCM và Email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. NOT-ADMIN-0149 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi FCM transport tắt (`IsConfigured=false`) nhưng SMTP bật -> `firebasePushEnabled=false, emailEnabled=true` [NOT-ADMIN-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0149 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi FCM transport tắt (`IsConfigured=false`) nhưng SMTP bật -> `firebasePushEnabled=false, emailEnabled=true` [NOT-ADMIN-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Khi FCM transport tắt (`IsConfigured=false`) nhưng SMTP bật -> `firebasePushEnabled=false, emailEnabled=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FCM disabled, SMTP enabled, 1 VIP. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: FCM disabled, SMTP enabled, 1 VIP. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; các cờ trạng thái trong kết quả phản ánh trung thực cấu hình thực tế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. NOT-ADMIN-0150 — POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi cả FCM và SMTP đều tắt -> vẫn lưu In-App và đẩy SignalR thành công [NOT-ADMIN-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0150 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/broadcast — Phân nhóm & Đa kênh: Khi cả FCM và SMTP đều tắt -> vẫn lưu In-App và đẩy SignalR thành công [NOT-ADMIN-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân giải tệp người nhận (`ALL \| VIP \| FREE`) và phát thông báo đa kênh: Khi cả FCM và SMTP đều tắt -> vẫn lưu In-App và đẩy SignalR thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: FCM disabled, SMTP disabled, 1 VIP. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/broadcast` với dữ liệu: audience="VIP" cùng payload theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra tập `UserId` được ghi vào `Notifications`, số lượt gọi SignalR group, FCM tokens và SMTP emails. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Audience: `"VIP"`; Điều kiện dữ liệu: FCM disabled, SMTP disabled, 1 VIP. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=1, firebasePushEnabled=false, emailEnabled=false, emailsSentCount=0`, SignalR vẫn bắn 1 sự kiện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.BroadcastFromAdminAsync/ResolveAudienceUserIdsAsync/SendOptionalAdminEmailsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. NOT-ADMIN-0151 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Danh sách lịch rỗng khi chưa cấu hình [NOT-ADMIN-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0151 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Danh sách lịch rỗng khi chưa cấu hình [NOT-ADMIN-0151] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Danh sách lịch rỗng khi chưa cấu hình. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 dòng trong `NotificationSchedules`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: 0 dòng trong `NotificationSchedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=[]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. NOT-ADMIN-0152 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Thứ tự sắp xếp: lịch đang bật (IsEnabled=true) đứng trước lịch tạm dừng, sau đó mới nhất trước [NOT-ADMIN-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0152 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Thứ tự sắp xếp: lịch đang bật (IsEnabled=true) đứng trước lịch tạm dừng, sau đó mới nhất trước [NOT-ADMIN-0152] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Thứ tự sắp xếp: lịch đang bật (IsEnabled=true) đứng trước lịch tạm dừng, sau đó mới nhất trước. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed S1 (paused, T3), S2 (enabled, T1), S3 (enabled, T2). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed S1 (paused, T3), S2 (enabled, T1), S3 (enabled, T2); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; thứ tự trả về đúng `[S3, S2, S1]` (`OrderByDescending(IsEnabled).ThenByDescending(CreatedAtUtc)`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. NOT-ADMIN-0153 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc cho CreatedAtUtc và LastTriggeredUtc = null [NOT-ADMIN-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0153 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc cho CreatedAtUtc và LastTriggeredUtc = null [NOT-ADMIN-0153] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Chuẩn hóa DateTimeKind.Utc cho CreatedAtUtc và LastTriggeredUtc = null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed lịch mới chưa từng chạy (`LastTriggeredUtc=null`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed lịch mới chưa từng chạy (`LastTriggeredUtc=null`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `createdAtUtc` có hậu tố `'Z'`, `lastTriggeredUtc=null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. NOT-ADMIN-0154 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc khi LastTriggeredUtc đã có giá trị [NOT-ADMIN-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0154 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chuẩn hóa DateTimeKind.Utc khi LastTriggeredUtc đã có giá trị [NOT-ADMIN-0154] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Chuẩn hóa DateTimeKind.Utc khi LastTriggeredUtc đã có giá trị. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed lịch có `LastTriggeredUtc=2026-12-18T02:00:00`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed lịch có `LastTriggeredUtc=2026-12-18T02:00:00`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `lastTriggeredUtc` trả đúng định dạng UTC `'Z'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. NOT-ADMIN-0155 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Fallback TargetUrl = '/announcements' khi cột DB lưu null [NOT-ADMIN-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0155 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Fallback TargetUrl = '/announcements' khi cột DB lưu null [NOT-ADMIN-0155] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Fallback TargetUrl = '/announcements' khi cột DB lưu null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed lịch trực tiếp vào DB với `TargetUrl=null`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed lịch trực tiếp vào DB với `TargetUrl=null`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `ToScheduleDto` trả `targetUrl='/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. NOT-ADMIN-0156 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Trả đủ thông tin lịch DAILY và MONTHLY (DayOfMonth, HourLocal, MinuteLocal, TimeZoneOffsetMinutes, SendEmail) [NOT-ADMIN-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0156 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Trả đủ thông tin lịch DAILY và MONTHLY (DayOfMonth, HourLocal, MinuteLocal, TimeZoneOffsetMinutes, SendEmail) [NOT-ADMIN-0156] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Trả đủ thông tin lịch DAILY và MONTHLY (DayOfMonth, HourLocal, MinuteLocal, TimeZoneOffsetMinutes, SendEmail). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 lịch DAILY và 1 lịch MONTHLY (`DayOfMonth=15`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed 1 lịch DAILY và 1 lịch MONTHLY (`DayOfMonth=15`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lịch DAILY có `dayOfMonth=null`, lịch MONTHLY có `dayOfMonth=15`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. NOT-ADMIN-0157 — GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tính bất biến read-only khi tải danh sách lịch [NOT-ADMIN-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0157 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tính bất biến read-only khi tải danh sách lịch [NOT-ADMIN-0157] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules`: Tính bất biến read-only khi tải danh sách lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 lịch; gọi GET 3 lần. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules`; Seed: Seed 2 lịch; gọi GET 3 lần; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | Cả 3 lần trả cùng kết quả, không sửa `UpdatedAtUtc`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. NOT-ADMIN-0158 — PUT /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PUT /api/notifications/admin/schedules [NOT-ADMIN-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0158 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PUT /api/notifications/admin/schedules [NOT-ADMIN-0158] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PUT /api/notifications/admin/schedules`: Sai HTTP method: PUT /api/notifications/admin/schedules. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 lịch. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/admin/schedules` với dữ liệu: {}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PUT /api/notifications/admin/schedules`; Seed: Seed 1 lịch; Body: `{}`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. NOT-ADMIN-0159 — DELETE /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: DELETE trực tiếp trên collection `/admin/schedules` không kèm ID [NOT-ADMIN-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0159 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: DELETE trực tiếp trên collection `/admin/schedules` không kèm ID [NOT-ADMIN-0159] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules`: Sai HTTP method: DELETE trực tiếp trên collection `/admin/schedules` không kèm ID. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 lịch. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules`; Seed: Seed 1 lịch; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; lịch hiện có không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. NOT-ADMIN-0160 — PATCH /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PATCH trực tiếp trên `/admin/schedules` [NOT-ADMIN-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0160 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules — Quản lý lịch định kỳ: Sai HTTP method: PATCH trực tiếp trên `/admin/schedules` [NOT-ADMIN-0160] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules`: Sai HTTP method: PATCH trực tiếp trên `/admin/schedules`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 lịch. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules` với dữ liệu: {}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules`; Seed: Seed 1 lịch; Body: `{}`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. NOT-ADMIN-0161 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY chuẩn với các giá trị mặc định (9:00 UTC+7, ALL, SendEmail=false) [NOT-ADMIN-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0161 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY chuẩn với các giá trị mặc định (9:00 UTC+7, ALL, SendEmail=false) [NOT-ADMIN-0161] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Tạo lịch DAILY chuẩn với các giá trị mặc định (9:00 UTC+7, ALL, SendEmail=false). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Mẹo bếp mỗi sáng","message":"Khám phá kỹ thuật mới"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Mẹo bếp mỗi sáng","message":"Khám phá kỹ thuật mới"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `message='Recurring schedule created.'`, `frequency='DAILY', audience='ALL', hourLocal=9, minuteLocal=0, timeZoneOffsetMinutes=420, sendEmail=false, isEnabled=true, targetUrl='/announcements', dayOfMonth=null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. NOT-ADMIN-0162 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch MONTHLY chuẩn cho nhóm VIP có bật gửi Email [NOT-ADMIN-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0162 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch MONTHLY chuẩn cho nhóm VIP có bật gửi Email [NOT-ADMIN-0162] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Tạo lịch MONTHLY chuẩn cho nhóm VIP có bật gửi Email. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Tạp chí tháng VIP","message":"Thực đơn mới","frequency":"MONTHLY","dayOfMonth":15,"hourLocal":8,"minuteLocal":30,"timeZoneOffsetMinutes":420,"audience":"VIP","targetUrl":"/recipes","sendEmail":true}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Tạp chí tháng VIP","message":"Thực đơn mới","frequency":"MONTHLY","dayOfMonth":15,"hourLocal":8,"minuteLocal":30,"timeZoneOffsetMinutes":420,"audience":"VIP","targetUrl":"/recipes","sendEmail":true}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đúng `frequency='MONTHLY', dayOfMonth=15, audience='VIP', sendEmail=true, isEnabled=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. NOT-ADMIN-0163 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY có gửi kèm DayOfMonth=20 -> hệ thống tự ép DayOfMonth về null [NOT-ADMIN-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0163 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch DAILY có gửi kèm DayOfMonth=20 -> hệ thống tự ép DayOfMonth về null [NOT-ADMIN-0163] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Tạo lịch DAILY có gửi kèm DayOfMonth=20 -> hệ thống tự ép DayOfMonth về null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily","message":"Msg","frequency":"DAILY","dayOfMonth":20}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Daily","message":"Msg","frequency":"DAILY","dayOfMonth":20}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; vì `frequency != MONTHLY` nên `dayOfMonth` lưu vào DB và trả về DTO là `null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. NOT-ADMIN-0164 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title rỗng `""` khi tạo lịch [NOT-ADMIN-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0164 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title rỗng `""` khi tạo lịch [NOT-ADMIN-0164] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Title rỗng `""` khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"","message":"Msg"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"","message":"Msg"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Title is required (1-150 characters).`; 0 lịch được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. NOT-ADMIN-0165 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title chỉ chứa khoảng trắng [NOT-ADMIN-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0165 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title chỉ chứa khoảng trắng [NOT-ADMIN-0165] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Title chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"   ","message":"Msg"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"   ","message":"Msg"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. NOT-ADMIN-0166 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên 1 ký tự [NOT-ADMIN-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0166 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên 1 ký tự [NOT-ADMIN-0166] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Title dài đúng biên 1 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"A","message":"Msg"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"A","message":"Msg"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Title='A'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. NOT-ADMIN-0167 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên tối đa 150 ký tự [NOT-ADMIN-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0167 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title dài đúng biên tối đa 150 ký tự [NOT-ADMIN-0167] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Title dài đúng biên tối đa 150 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"<150 ký tự>","message":"Msg"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"<150 ký tự>","message":"Msg"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đủ 150 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. NOT-ADMIN-0168 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title vượt biên 151 ký tự [NOT-ADMIN-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0168 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Title vượt biên 151 ký tự [NOT-ADMIN-0168] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Title vượt biên 151 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"<151 ký tự>","message":"Msg"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"<151 ký tự>","message":"Msg"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Title is required (1-150 characters).`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. NOT-ADMIN-0169 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message rỗng `""` khi tạo lịch [NOT-ADMIN-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0169 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message rỗng `""` khi tạo lịch [NOT-ADMIN-0169] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Message rỗng `""` khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily","message":""}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Daily","message":""}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Message is required (1-1000 characters).`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. NOT-ADMIN-0170 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message chỉ chứa khoảng trắng [NOT-ADMIN-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0170 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message chỉ chứa khoảng trắng [NOT-ADMIN-0170] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Message chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily","message":"   "}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Daily","message":"   "}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. NOT-ADMIN-0171 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message dài đúng biên tối đa 1000 ký tự [NOT-ADMIN-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0171 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message dài đúng biên tối đa 1000 ký tự [NOT-ADMIN-0171] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Message dài đúng biên tối đa 1000 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily","message":"<1000 ký tự>"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Daily","message":"<1000 ký tự>"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đủ 1000 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. NOT-ADMIN-0172 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message vượt biên 1001 ký tự [NOT-ADMIN-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0172 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Message vượt biên 1001 ký tự [NOT-ADMIN-0172] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Message vượt biên 1001 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"Daily","message":"<1001 ký tự>"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"Daily","message":"<1001 ký tự>"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Message is required (1-1000 characters).`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. NOT-ADMIN-0173 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience chữ thường `'  free  '` -> chuẩn hóa thành `'FREE'` [NOT-ADMIN-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0173 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience chữ thường `'  free  '` -> chuẩn hóa thành `'FREE'` [NOT-ADMIN-0173] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Audience chữ thường `'  free  '` -> chuẩn hóa thành `'FREE'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":"  free  "}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","audience":"  free  "}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `audience='FREE'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. NOT-ADMIN-0174 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0174 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience = null -> mặc định `'ALL'` [NOT-ADMIN-0174] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Audience = null -> mặc định `'ALL'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":null}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","audience":null}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `audience='ALL'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. NOT-ADMIN-0175 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience rỗng `""` -> lỗi 400 [NOT-ADMIN-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0175 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience rỗng `""` -> lỗi 400 [NOT-ADMIN-0175] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Audience rỗng `""` -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":""}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","audience":""}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Audience must be ALL, VIP, or FREE.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. NOT-ADMIN-0176 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience không hợp lệ `'SUBSCRIBERS'` -> lỗi 400 [NOT-ADMIN-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0176 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Audience không hợp lệ `'SUBSCRIBERS'` -> lỗi 400 [NOT-ADMIN-0176] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Audience không hợp lệ `'SUBSCRIBERS'` -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":"SUBSCRIBERS"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","audience":"SUBSCRIBERS"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. NOT-ADMIN-0177 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'  daily  '` -> chuẩn hóa `'DAILY'` [NOT-ADMIN-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0177 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'  daily  '` -> chuẩn hóa `'DAILY'` [NOT-ADMIN-0177] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency chữ thường `'  daily  '` -> chuẩn hóa `'DAILY'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"  daily  "}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"  daily  "}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `frequency='DAILY'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. NOT-ADMIN-0178 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'monthly'` kèm `dayOfMonth=1` -> chuẩn hóa `'MONTHLY'` [NOT-ADMIN-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0178 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency chữ thường `'monthly'` kèm `dayOfMonth=1` -> chuẩn hóa `'MONTHLY'` [NOT-ADMIN-0178] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency chữ thường `'monthly'` kèm `dayOfMonth=1` -> chuẩn hóa `'MONTHLY'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"monthly","dayOfMonth":1}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"monthly","dayOfMonth":1}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `frequency='MONTHLY', dayOfMonth=1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. NOT-ADMIN-0179 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = null -> mặc định `'DAILY'` [NOT-ADMIN-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0179 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = null -> mặc định `'DAILY'` [NOT-ADMIN-0179] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = null -> mặc định `'DAILY'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":null}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":null}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `frequency='DAILY'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. NOT-ADMIN-0180 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency rỗng `""` -> lỗi 400 [NOT-ADMIN-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0180 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency rỗng `""` -> lỗi 400 [NOT-ADMIN-0180] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency rỗng `""` -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":""}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":""}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Frequency must be DAILY or MONTHLY.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 181. NOT-ADMIN-0181 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'WEEKLY'` -> lỗi 400 [NOT-ADMIN-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0181 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'WEEKLY'` -> lỗi 400 [NOT-ADMIN-0181] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency không hỗ trợ `'WEEKLY'` -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"WEEKLY"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"WEEKLY"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `Frequency must be DAILY or MONTHLY.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 182. NOT-ADMIN-0182 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'HOURLY'` -> lỗi 400 [NOT-ADMIN-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0182 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency không hỗ trợ `'HOURLY'` -> lỗi 400 [NOT-ADMIN-0182] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency không hỗ trợ `'HOURLY'` -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"HOURLY"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"HOURLY"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 183. NOT-ADMIN-0183 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY nhưng thiếu DayOfMonth (null) -> lỗi 400 [NOT-ADMIN-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0183 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY nhưng thiếu DayOfMonth (null) -> lỗi 400 [NOT-ADMIN-0183] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY nhưng thiếu DayOfMonth (null) -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":null}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":null}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `DayOfMonth must be between 1 and 31 for monthly schedules.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 184. NOT-ADMIN-0184 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 0 (dưới biên) -> lỗi 400 [NOT-ADMIN-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0184 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 0 (dưới biên) -> lỗi 400 [NOT-ADMIN-0184] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = 0 (dưới biên) -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 185. NOT-ADMIN-0185 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = -5 -> lỗi 400 [NOT-ADMIN-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0185 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = -5 -> lỗi 400 [NOT-ADMIN-0185] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = -5 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":-5}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":-5}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 186. NOT-ADMIN-0186 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên dưới DayOfMonth = 1 -> hợp lệ 200 [NOT-ADMIN-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0186 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên dưới DayOfMonth = 1 -> hợp lệ 200 [NOT-ADMIN-0186] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với biên dưới DayOfMonth = 1 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":1}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":1}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `dayOfMonth=1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 187. NOT-ADMIN-0187 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 28 -> hợp lệ 200 [NOT-ADMIN-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0187 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 28 -> hợp lệ 200 [NOT-ADMIN-0187] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = 28 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":28}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":28}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `dayOfMonth=28`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 188. NOT-ADMIN-0188 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 29 (ngày năm nhuận) -> hợp lệ 200 [NOT-ADMIN-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0188 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 29 (ngày năm nhuận) -> hợp lệ 200 [NOT-ADMIN-0188] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = 29 (ngày năm nhuận) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":29}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":29}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `dayOfMonth=29`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 189. NOT-ADMIN-0189 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 30 -> hợp lệ 200 [NOT-ADMIN-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0189 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 30 -> hợp lệ 200 [NOT-ADMIN-0189] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = 30 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":30}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":30}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `dayOfMonth=30`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 190. NOT-ADMIN-0190 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên trên DayOfMonth = 31 -> hợp lệ 200 [NOT-ADMIN-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0190 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với biên trên DayOfMonth = 31 -> hợp lệ 200 [NOT-ADMIN-0190] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với biên trên DayOfMonth = 31 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":31}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":31}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `dayOfMonth=31` (worker sẽ tự clamp cho tháng ngắn). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 191. NOT-ADMIN-0191 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 32 (vượt biên) -> lỗi 400 [NOT-ADMIN-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0191 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Frequency = MONTHLY với DayOfMonth = 32 (vượt biên) -> lỗi 400 [NOT-ADMIN-0191] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Frequency = MONTHLY với DayOfMonth = 32 (vượt biên) -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":32}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","frequency":"MONTHLY","dayOfMonth":32}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `DayOfMonth must be between 1 and 31 for monthly schedules.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 192. NOT-ADMIN-0192 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới HourLocal = 0 (nửa đêm 00:00) -> hợp lệ 200 [NOT-ADMIN-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0192 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới HourLocal = 0 (nửa đêm 00:00) -> hợp lệ 200 [NOT-ADMIN-0192] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên dưới HourLocal = 0 (nửa đêm 00:00) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":0,"minuteLocal":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":0,"minuteLocal":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `hourLocal=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 193. NOT-ADMIN-0193 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên HourLocal = 23 (23:59) -> hợp lệ 200 [NOT-ADMIN-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0193 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên HourLocal = 23 (23:59) -> hợp lệ 200 [NOT-ADMIN-0193] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên trên HourLocal = 23 (23:59) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":23,"minuteLocal":59}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":23,"minuteLocal":59}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `hourLocal=23, minuteLocal=59`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 194. NOT-ADMIN-0194 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên HourLocal = -1 -> lỗi 400 [NOT-ADMIN-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0194 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên HourLocal = -1 -> lỗi 400 [NOT-ADMIN-0194] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Dưới biên HourLocal = -1 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":-1,"minuteLocal":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":-1,"minuteLocal":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `HourLocal (0-23) and MinuteLocal (0-59) must be valid.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 195. NOT-ADMIN-0195 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên HourLocal = 24 -> lỗi 400 [NOT-ADMIN-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0195 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên HourLocal = 24 -> lỗi 400 [NOT-ADMIN-0195] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Vượt biên HourLocal = 24 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":24,"minuteLocal":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":24,"minuteLocal":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 196. NOT-ADMIN-0196 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới MinuteLocal = 0 -> hợp lệ 200 [NOT-ADMIN-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0196 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới MinuteLocal = 0 -> hợp lệ 200 [NOT-ADMIN-0196] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên dưới MinuteLocal = 0 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":9,"minuteLocal":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":9,"minuteLocal":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `minuteLocal=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 197. NOT-ADMIN-0197 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên MinuteLocal = 59 -> hợp lệ 200 [NOT-ADMIN-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0197 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên MinuteLocal = 59 -> hợp lệ 200 [NOT-ADMIN-0197] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên trên MinuteLocal = 59 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":9,"minuteLocal":59}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":9,"minuteLocal":59}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `minuteLocal=59`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 198. NOT-ADMIN-0198 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên MinuteLocal = -1 -> lỗi 400 [NOT-ADMIN-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0198 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên MinuteLocal = -1 -> lỗi 400 [NOT-ADMIN-0198] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Dưới biên MinuteLocal = -1 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":9,"minuteLocal":-1}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":9,"minuteLocal":-1}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `HourLocal (0-23) and MinuteLocal (0-59) must be valid.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 199. NOT-ADMIN-0199 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên MinuteLocal = 60 -> lỗi 400 [NOT-ADMIN-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0199 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên MinuteLocal = 60 -> lỗi 400 [NOT-ADMIN-0199] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Vượt biên MinuteLocal = 60 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","hourLocal":9,"minuteLocal":60}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","hourLocal":9,"minuteLocal":60}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 200. NOT-ADMIN-0200 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới múi giờ TimeZoneOffsetMinutes = -720 (UTC-12) -> hợp lệ 200 [NOT-ADMIN-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0200 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên dưới múi giờ TimeZoneOffsetMinutes = -720 (UTC-12) -> hợp lệ 200 [NOT-ADMIN-0200] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên dưới múi giờ TimeZoneOffsetMinutes = -720 (UTC-12) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":-720}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":-720}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `timeZoneOffsetMinutes=-720`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 201. NOT-ADMIN-0201 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ chuẩn UTC TimeZoneOffsetMinutes = 0 -> hợp lệ 200 [NOT-ADMIN-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0201 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ chuẩn UTC TimeZoneOffsetMinutes = 0 -> hợp lệ 200 [NOT-ADMIN-0201] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Múi giờ chuẩn UTC TimeZoneOffsetMinutes = 0 -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":0}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":0}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `timeZoneOffsetMinutes=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 202. NOT-ADMIN-0202 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ lẻ TimeZoneOffsetMinutes = 330 (Ấn Độ UTC+5:30) -> hợp lệ 200 [NOT-ADMIN-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0202 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Múi giờ lẻ TimeZoneOffsetMinutes = 330 (Ấn Độ UTC+5:30) -> hợp lệ 200 [NOT-ADMIN-0202] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Múi giờ lẻ TimeZoneOffsetMinutes = 330 (Ấn Độ UTC+5:30) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":330}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":330}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `timeZoneOffsetMinutes=330`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 203. NOT-ADMIN-0203 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên múi giờ TimeZoneOffsetMinutes = 840 (Kiribati UTC+14) -> hợp lệ 200 [NOT-ADMIN-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0203 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Biên trên múi giờ TimeZoneOffsetMinutes = 840 (Kiribati UTC+14) -> hợp lệ 200 [NOT-ADMIN-0203] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Biên trên múi giờ TimeZoneOffsetMinutes = 840 (Kiribati UTC+14) -> hợp lệ 200. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":840}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":840}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `timeZoneOffsetMinutes=840`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 204. NOT-ADMIN-0204 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên múi giờ TimeZoneOffsetMinutes = -721 -> lỗi 400 [NOT-ADMIN-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0204 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Dưới biên múi giờ TimeZoneOffsetMinutes = -721 -> lỗi 400 [NOT-ADMIN-0204] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Dưới biên múi giờ TimeZoneOffsetMinutes = -721 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":-721}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":-721}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `TimeZoneOffsetMinutes must be between -720 and 840.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 205. NOT-ADMIN-0205 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên múi giờ TimeZoneOffsetMinutes = 841 -> lỗi 400 [NOT-ADMIN-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0205 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Vượt biên múi giờ TimeZoneOffsetMinutes = 841 -> lỗi 400 [NOT-ADMIN-0205] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Vượt biên múi giờ TimeZoneOffsetMinutes = 841 -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","timeZoneOffsetMinutes":841}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","timeZoneOffsetMinutes":841}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 206. NOT-ADMIN-0206 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl nội bộ hợp lệ `'/contests'` khi tạo lịch [NOT-ADMIN-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0206 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl nội bộ hợp lệ `'/contests'` khi tạo lịch [NOT-ADMIN-0206] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: TargetUrl nội bộ hợp lệ `'/contests'` khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"/contests"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"/contests"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `targetUrl='/contests'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 207. NOT-ADMIN-0207 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl tuyệt đối HTTPS hợp lệ khi tạo lịch [NOT-ADMIN-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0207 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl tuyệt đối HTTPS hợp lệ khi tạo lịch [NOT-ADMIN-0207] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: TargetUrl tuyệt đối HTTPS hợp lệ khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"https://jamesthew.example.com/tips"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"https://jamesthew.example.com/tips"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 208. NOT-ADMIN-0208 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl = null -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0208 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl = null -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0208] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: TargetUrl = null -> mặc định `'/announcements'` khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":null}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":null}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `targetUrl='/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 209. NOT-ADMIN-0209 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl rỗng `""` -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0209 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: TargetUrl rỗng `""` -> mặc định `'/announcements'` khi tạo lịch [NOT-ADMIN-0209] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: TargetUrl rỗng `""` -> mặc định `'/announcements'` khi tạo lịch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":""}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":""}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `targetUrl='/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 210. NOT-ADMIN-0210 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `//evil.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0210 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `//evil.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0210] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Chặn TargetUrl `//evil.example.test` khi tạo lịch -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"//evil.example.test"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"//evil.example.test"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `TargetUrl must be a relative path starting with '/' or an https:// URL.`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 211. NOT-ADMIN-0211 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `javascript:alert(1)` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0211 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `javascript:alert(1)` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0211] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Chặn TargetUrl `javascript:alert(1)` khi tạo lịch -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"javascript:alert(1)"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"javascript:alert(1)"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 212. NOT-ADMIN-0212 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `http://insecure.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0212 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl `http://insecure.example.test` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0212] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Chặn TargetUrl `http://insecure.example.test` khi tạo lịch -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"http://insecure.example.test"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"http://insecure.example.test"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 213. NOT-ADMIN-0213 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl thiếu dấu `/` đầu `tips/daily` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0213 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Chặn TargetUrl thiếu dấu `/` đầu `tips/daily` khi tạo lịch -> lỗi 400 [NOT-ADMIN-0213] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Chặn TargetUrl thiếu dấu `/` đầu `tips/daily` khi tạo lịch -> lỗi 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","targetUrl":"tips/daily"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: DB rỗng; Body: `{"title":"T","message":"M","targetUrl":"tips/daily"}`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 214. NOT-ADMIN-0214 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch không kích hoạt phát thông báo ngay lập tức (LastTriggeredUtc == null) [NOT-ADMIN-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0214 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Tạo lịch không kích hoạt phát thông báo ngay lập tức (LastTriggeredUtc == null) [NOT-ADMIN-0214] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Tạo lịch không kích hoạt phát thông báo ngay lập tức (LastTriggeredUtc == null). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 VIP recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":"VIP"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: Seed 2 VIP recipients; Body: `{"title":"T","message":"M","audience":"VIP"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lịch lưu với `lastTriggeredUtc=null` và bảng `Notifications` vẫn 0 dòng cho đến khi tới giờ hoặc bấm `run-now`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 215. NOT-ADMIN-0215 — POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Cho phép tạo lịch cho Audience='VIP' ngay cả khi hiện tại hệ thống chưa có VIP nào [NOT-ADMIN-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0215 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules — Quản lý lịch định kỳ: Cho phép tạo lịch cho Audience='VIP' ngay cả khi hiện tại hệ thống chưa có VIP nào [NOT-ADMIN-0215] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules`: Cho phép tạo lịch cho Audience='VIP' ngay cả khi hiện tại hệ thống chưa có VIP nào. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 recipients trong DB. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules` với dữ liệu: {"title":"T","message":"M","audience":"VIP"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules`; Seed: 0 recipients trong DB; Body: `{"title":"T","message":"M","audience":"VIP"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; khác với broadcast tức thời, việc tạo cấu hình lịch không yêu cầu phải có sẵn recipient tại thời điểm cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 216. NOT-ADMIN-0216 — PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Tạm dừng lịch đang bật (IsEnabled: true -> false) [NOT-ADMIN-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0216 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Tạm dừng lịch đang bật (IsEnabled: true -> false) [NOT-ADMIN-0216] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/1/toggle`: Tạm dừng lịch đang bật (IsEnabled: true -> false). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`IsEnabled=true`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.isEnabled=false`, `message='Recurring schedule paused.'`, `UpdatedAtUtc` tăng lên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 217. NOT-ADMIN-0217 — PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Bật lại lịch đang tạm dừng (IsEnabled: false -> true) [NOT-ADMIN-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0217 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Bật lại lịch đang tạm dừng (IsEnabled: false -> true) [NOT-ADMIN-0217] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/1/toggle`: Bật lại lịch đang tạm dừng (IsEnabled: false -> true). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`IsEnabled=false`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.isEnabled=true`, `message='Recurring schedule enabled.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 218. NOT-ADMIN-0218 — PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle khứ hồi 2 lần liên tiếp (true -> false -> true) bảo toàn mọi cấu hình khác [NOT-ADMIN-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0218 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle khứ hồi 2 lần liên tiếp (true -> false -> true) bảo toàn mọi cấu hình khác [NOT-ADMIN-0218] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/1/toggle`: Toggle khứ hồi 2 lần liên tiếp (true -> false -> true) bảo toàn mọi cấu hình khác. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`DAILY, HourLocal=8, Audience='VIP'`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`DAILY, HourLocal=8, Audience='VIP'`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | Cả 2 lần trả 200 OK; trạng thái quay về `IsEnabled=true` và các trường giờ/audience/title giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 219. NOT-ADMIN-0219 — PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle không làm mất giá trị LastTriggeredUtc đã ghi nhận trước đó [NOT-ADMIN-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0219 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Toggle không làm mất giá trị LastTriggeredUtc đã ghi nhận trước đó [NOT-ADMIN-0219] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/1/toggle`: Toggle không làm mất giá trị LastTriggeredUtc đã ghi nhận trước đó. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 có `LastTriggeredUtc=2026-12-18T02:00:00Z`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 có `LastTriggeredUtc=2026-12-18T02:00:00Z`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.lastTriggeredUtc` giữ nguyên mốc cũ để bật lại trong cùng ngày không bị bắn trùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 220. NOT-ADMIN-0220 — PATCH /api/notifications/admin/schedules/999999/toggle — Quản lý lịch định kỳ: Toggle scheduleId dương không tồn tại -> trả 404 Not Found [NOT-ADMIN-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0220 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/999999/toggle — Quản lý lịch định kỳ: Toggle scheduleId dương không tồn tại -> trả 404 Not Found [NOT-ADMIN-0220] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/999999/toggle`: Toggle scheduleId dương không tồn tại -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/999999/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/999999/toggle`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse.Fail("Recurring schedule not found.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 221. NOT-ADMIN-0221 — PATCH /api/notifications/admin/schedules/0/toggle — Quản lý lịch định kỳ: Toggle scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0221 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/0/toggle — Quản lý lịch định kỳ: Toggle scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0221] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/0/toggle`: Toggle scheduleId = 0 -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/0/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/0/toggle`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 222. NOT-ADMIN-0222 — PATCH /api/notifications/admin/schedules/-1/toggle — Quản lý lịch định kỳ: Toggle scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0222 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/-1/toggle — Quản lý lịch định kỳ: Toggle scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0222] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/-1/toggle`: Toggle scheduleId âm (-1) -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/-1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/-1/toggle`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 223. NOT-ADMIN-0223 — PATCH /api/notifications/admin/schedules/abc/toggle — Quản lý lịch định kỳ: Toggle với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0223 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/abc/toggle — Quản lý lịch định kỳ: Toggle với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0223] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/abc/toggle`: Toggle với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/abc/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/abc/toggle`; Seed: DB có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found từ bộ định tuyến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 224. NOT-ADMIN-0224 — GET /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng GET thay vì PATCH trên `/toggle` [NOT-ADMIN-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0224 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng GET thay vì PATCH trên `/toggle` [NOT-ADMIN-0224] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules/1/toggle`: Sai HTTP method: dùng GET thay vì PATCH trên `/toggle`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`IsEnabled=true`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; `IsEnabled` vẫn giữ `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 225. NOT-ADMIN-0225 — POST /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng POST thay vì PATCH trên `/toggle` [NOT-ADMIN-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0225 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng POST thay vì PATCH trên `/toggle` [NOT-ADMIN-0225] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/toggle`: Sai HTTP method: dùng POST thay vì PATCH trên `/toggle`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`IsEnabled=true`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 226. NOT-ADMIN-0226 — DELETE /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng DELETE trên `/toggle` [NOT-ADMIN-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0226 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Sai HTTP method: dùng DELETE trên `/toggle` [NOT-ADMIN-0226] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1/toggle`: Sai HTTP method: dùng DELETE trên `/toggle`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; lịch không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 227. NOT-ADMIN-0227 — PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Cô lập: toggle ScheduleId=1 không ảnh hưởng trạng thái IsEnabled của ScheduleId=2 [NOT-ADMIN-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0227 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/admin/schedules/1/toggle — Quản lý lịch định kỳ: Cô lập: toggle ScheduleId=1 không ảnh hưởng trạng thái IsEnabled của ScheduleId=2 [NOT-ADMIN-0227] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PATCH /api/notifications/admin/schedules/1/toggle`: Cô lập: toggle ScheduleId=1 không ảnh hưởng trạng thái IsEnabled của ScheduleId=2. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`true`) và ScheduleId=2 (`true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/admin/schedules/1/toggle` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Seed: Seed ScheduleId=1 (`true`) và ScheduleId=2 (`true`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chỉ ScheduleId=1 chuyển `false`, ScheduleId=2 vẫn `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 228. NOT-ADMIN-0228 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang bật tới tập người nhận hợp lệ [NOT-ADMIN-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0228 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang bật tới tập người nhận hợp lệ [NOT-ADMIN-0228] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Kích hoạt chạy ngay lịch đang bật tới tập người nhận hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`IsEnabled=true, Audience='VIP', SendEmail=true`), 2 VIP active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`IsEnabled=true, Audience='VIP', SendEmail=true`), 2 VIP active; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`, `emailsSentCount=2`, cập nhật `LastTriggeredUtc`, `message='Schedule dispatched to 2 recipient(s).'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 229. NOT-ADMIN-0229 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang tạm dừng (IsEnabled=false) vẫn được phép chạy thủ công [NOT-ADMIN-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0229 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Kích hoạt chạy ngay lịch đang tạm dừng (IsEnabled=false) vẫn được phép chạy thủ công [NOT-ADMIN-0229] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Kích hoạt chạy ngay lịch đang tạm dừng (IsEnabled=false) vẫn được phép chạy thủ công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`IsEnabled=false, Audience='ALL'`), 2 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`IsEnabled=false, Audience='ALL'`), 2 active recipients; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `DispatchScheduleAsync` không chặn khi `IsEnabled=false` nên Admin test chạy tay vẫn gửi đủ 2 người nhận! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 230. NOT-ADMIN-0230 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Bấm run-now 2 lần liên tiếp trong cùng một ngày đều phát thông báo nhờ periodKey `manual.{guid}` [NOT-ADMIN-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0230 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Bấm run-now 2 lần liên tiếp trong cùng một ngày đều phát thông báo nhờ periodKey `manual.{guid}` [NOT-ADMIN-0230] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Bấm run-now 2 lần liên tiếp trong cùng một ngày đều phát thông báo nhờ periodKey `manual.{guid}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`Audience='VIP'`), 1 VIP active; gọi `POST /run-now` 2 lần. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`Audience='VIP'`), 1 VIP active; gọi `POST /run-now` 2 lần; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | Cả 2 lần đều trả HTTP 200 OK với `recipientCount=1` vì mỗi lần controller sinh `periodKey = "manual." + Guid.NewGuid()`, tạo 2 dòng thông báo độc lập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 231. NOT-ADMIN-0231 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now cập nhật LastTriggeredUtc khiến worker tự động trong cùng ngày đó không bắn lặp lần nữa [NOT-ADMIN-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0231 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now cập nhật LastTriggeredUtc khiến worker tự động trong cùng ngày đó không bắn lặp lần nữa [NOT-ADMIN-0231] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Chạy run-now cập nhật LastTriggeredUtc khiến worker tự động trong cùng ngày đó không bắn lặp lần nữa. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`DAILY 09:00 UTC+7, LastTriggeredUtc=null`); lúc `08:30` Admin bấm `run-now`, lúc `09:05` `RecurringNotificationWorker` quét. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`DAILY 09:00 UTC+7, LastTriggeredUtc=null`); lúc `08:30` Admin bấm `run-now`, lúc `09:05` `RecurringNotificationWorker` quét; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | `run-now` cập nhật `LastTriggeredUtc` sang ngày hôm nay -> khi tới `09:05`, `ResolveDuePeriodKey` thấy `lastPeriodKey == today` nên bỏ qua không gửi trùng! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 232. NOT-ADMIN-0232 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = false khi run-now không gửi email dù SMTP đang bật [NOT-ADMIN-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0232 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = false khi run-now không gửi email dù SMTP đang bật [NOT-ADMIN-0232] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Lịch có SendEmail = false khi run-now không gửi email dù SMTP đang bật. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`SendEmail=false`), SMTP bật, 2 recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`SendEmail=false`), SMTP bật, 2 recipients; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2, emailEnabled=true, emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 233. NOT-ADMIN-0233 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = true nhưng SMTP tắt khi run-now [NOT-ADMIN-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0233 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Lịch có SendEmail = true nhưng SMTP tắt khi run-now [NOT-ADMIN-0233] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Lịch có SendEmail = true nhưng SMTP tắt khi run-now. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`SendEmail=true`), SMTP tắt, 2 recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`SendEmail=true`), SMTP tắt, 2 recipients; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2, emailEnabled=false, emailsSentCount=0`, In-App/SignalR/FCM vẫn gửi đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 234. NOT-ADMIN-0234 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Định dạng EventKey chuẩn `admin.schedule:{scheduleId}:manual.{guid}:user:{userId}` [NOT-ADMIN-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0234 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Định dạng EventKey chuẩn `admin.schedule:{scheduleId}:manual.{guid}:user:{userId}` [NOT-ADMIN-0234] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Định dạng EventKey chuẩn `admin.schedule:{scheduleId}:manual.{guid}:user:{userId}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1, User 2001 active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1, User 2001 active; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cột `EventKey` trong DB khớp tiền tố `admin.schedule:1:manual.` và hậu tố `:user:2001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 235. NOT-ADMIN-0235 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now khi tập Audience hiện tại có 0 người nhận đủ điều kiện -> trả 400 Bad Request [NOT-ADMIN-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0235 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Chạy run-now khi tập Audience hiện tại có 0 người nhận đủ điều kiện -> trả 400 Bad Request [NOT-ADMIN-0235] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Chạy run-now khi tập Audience hiện tại có 0 người nhận đủ điều kiện -> trả 400 Bad Request. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`Audience='VIP'`), nhưng DB không có VIP nào còn hạn. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`Audience='VIP'`), nhưng DB không có VIP nào còn hạn; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='No eligible recipients found for the selected audience.'`; `LastTriggeredUtc` không bị cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 236. NOT-ADMIN-0236 — POST /api/notifications/admin/schedules/999999/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId không tồn tại -> trả 400 Bad Request theo contract controller hiện hành [NOT-ADMIN-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0236 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/999999/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId không tồn tại -> trả 400 Bad Request theo contract controller hiện hành [NOT-ADMIN-0236] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/999999/run-now`: Chạy run-now với scheduleId không tồn tại -> trả 400 Bad Request theo contract controller hiện hành. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/999999/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/999999/run-now`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request kèm `ApiResponse.Fail("Recurring schedule not found.")` (lưu ý: `RunAdminScheduleNow` trả `BadRequest` cho mọi `result.Success == false`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Lưu ý contract: `RunAdminScheduleNow` trả HTTP 400 cho mọi `result.Success == false` (kể cả không tìm thấy scheduleId), khác với `Toggle`/`Delete` trả HTTP 404. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 237. NOT-ADMIN-0237 — POST /api/notifications/admin/schedules/0/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId = 0 -> trả 400 Bad Request [NOT-ADMIN-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0237 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/0/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId = 0 -> trả 400 Bad Request [NOT-ADMIN-0237] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/0/run-now`: Chạy run-now với scheduleId = 0 -> trả 400 Bad Request. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/0/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/0/run-now`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request (`Recurring schedule not found.`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 238. NOT-ADMIN-0238 — POST /api/notifications/admin/schedules/-5/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId âm (-5) -> trả 400 Bad Request [NOT-ADMIN-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0238 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/-5/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId âm (-5) -> trả 400 Bad Request [NOT-ADMIN-0238] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/-5/run-now`: Chạy run-now với scheduleId âm (-5) -> trả 400 Bad Request. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/-5/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/-5/run-now`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 239. NOT-ADMIN-0239 — POST /api/notifications/admin/schedules/abc/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0239 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/abc/run-now — Quản lý lịch định kỳ: Chạy run-now với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0239] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/abc/run-now`: Chạy run-now với scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/abc/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/abc/run-now`; Seed: DB có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found từ bộ định tuyến ASP.NET Core. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 240. NOT-ADMIN-0240 — GET /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi GET trên `/run-now` phải bị từ chối 405 (chống kích hoạt nhầm khi prefetch link) [NOT-ADMIN-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0240 |
| 3 | **Tên kiểm thử** | GET /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi GET trên `/run-now` phải bị từ chối 405 (chống kích hoạt nhầm khi prefetch link) [NOT-ADMIN-0240] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `GET /api/notifications/admin/schedules/1/run-now`: Sai HTTP method: gọi GET trên `/run-now` phải bị từ chối 405 (chống kích hoạt nhầm khi prefetch link). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1, 2 VIP active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `GET /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1, 2 VIP active; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed vì endpoint khai báo `[HttpPost("admin/schedules/{scheduleId:int}/run-now")]`; 0 thông báo phát đi! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 241. NOT-ADMIN-0241 — PUT /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT trên `/run-now` [NOT-ADMIN-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0241 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT trên `/run-now` [NOT-ADMIN-0241] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PUT /api/notifications/admin/schedules/1/run-now`: Sai HTTP method: gọi PUT trên `/run-now`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PUT /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 242. NOT-ADMIN-0242 — DELETE /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi DELETE trên `/run-now` [NOT-ADMIN-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0242 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Sai HTTP method: gọi DELETE trên `/run-now` [NOT-ADMIN-0242] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1/run-now`: Sai HTTP method: gọi DELETE trên `/run-now`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 243. NOT-ADMIN-0243 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='ALL' bao gồm cả thiết bị trong DeviceTokens [NOT-ADMIN-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0243 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='ALL' bao gồm cả thiết bị trong DeviceTokens [NOT-ADMIN-0243] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Run-now với Audience='ALL' bao gồm cả thiết bị trong DeviceTokens. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`Audience='ALL'`), 1 active Recipient + 1 user chỉ có DeviceToken. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`Audience='ALL'`), 1 active Recipient + 1 user chỉ có DeviceToken; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 244. NOT-ADMIN-0244 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='FREE' chỉ gửi cho tài khoản không phải VIP [NOT-ADMIN-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0244 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now với Audience='FREE' chỉ gửi cho tài khoản không phải VIP [NOT-ADMIN-0244] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Run-now với Audience='FREE' chỉ gửi cho tài khoản không phải VIP. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`Audience='FREE'`), 1 VIP + 2 FREE active. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`Audience='FREE'`), 1 VIP + 2 FREE active; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 245. NOT-ADMIN-0245 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now chia lô an toàn trên 550 người nhận (`Chunk(500)`) [NOT-ADMIN-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0245 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now chia lô an toàn trên 550 người nhận (`Chunk(500)`) [NOT-ADMIN-0245] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Run-now chia lô an toàn trên 550 người nhận (`Chunk(500)`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 (`Audience='ALL'`), seed 550 active recipients. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1 (`Audience='ALL'`), seed 550 active recipients; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `recipientCount=550`, xử lý mượt qua 2 lô 500 và 50. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 246. NOT-ADMIN-0246 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now đẩy SignalR và FCM đồng bộ với bản ghi đã lưu [NOT-ADMIN-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0246 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now đẩy SignalR và FCM đồng bộ với bản ghi đã lưu [NOT-ADMIN-0246] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Run-now đẩy SignalR và FCM đồng bộ với bản ghi đã lưu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1, User 2001 có kết nối group `'2001'` và 1 FCM token. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: ScheduleId=1, User 2001 có kết nối group `'2001'` và 1 FCM token; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả SignalR spy và FCM spy đều nhận đúng thông báo có `NotificationId > 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 247. NOT-ADMIN-0247 — POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now khi cột TargetUrl trong DB là null -> fallback an toàn về `'/announcements'` [NOT-ADMIN-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0247 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1/run-now — Quản lý lịch định kỳ: Run-now khi cột TargetUrl trong DB là null -> fallback an toàn về `'/announcements'` [NOT-ADMIN-0247] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1/run-now`: Run-now khi cột TargetUrl trong DB là null -> fallback an toàn về `'/announcements'`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 với `TargetUrl=null`, 1 active recipient. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1/run-now` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1/run-now`; Seed: Seed ScheduleId=1 với `TargetUrl=null`, 1 active recipient; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; bản ghi `NotificationRecord` mới nhận `TargetUrl='/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 248. NOT-ADMIN-0248 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang bật thành công [NOT-ADMIN-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0248 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang bật thành công [NOT-ADMIN-0248] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Xóa lịch định kỳ đang bật thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=true`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1 (`IsEnabled=true`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=true`, `message='Recurring schedule deleted.'`; bản ghi bị xóa khỏi `NotificationSchedules`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 249. NOT-ADMIN-0249 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang tạm dừng thành công [NOT-ADMIN-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0249 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch định kỳ đang tạm dừng thành công [NOT-ADMIN-0249] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Xóa lịch định kỳ đang tạm dừng thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 (`IsEnabled=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1 (`IsEnabled=false`); Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lịch bị xóa sạch khỏi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 250. NOT-ADMIN-0250 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi GET /admin/schedules sau khi DELETE xác nhận lịch đã biến mất [NOT-ADMIN-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0250 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi GET /admin/schedules sau khi DELETE xác nhận lịch đã biến mất [NOT-ADMIN-0250] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Gọi GET /admin/schedules sau khi DELETE xác nhận lịch đã biến mất. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 và 2 -> DELETE 1 -> GET `/admin/schedules`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1 và 2 -> DELETE 1 -> GET `/admin/schedules`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | Danh sách chỉ còn ScheduleId=2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 251. NOT-ADMIN-0251 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi DELETE lần thứ hai trên cùng scheduleId đã xóa -> trả 404 Not Found [NOT-ADMIN-0251]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 251 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0251 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi DELETE lần thứ hai trên cùng scheduleId đã xóa -> trả 404 Not Found [NOT-ADMIN-0251] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Gọi DELETE lần thứ hai trên cùng scheduleId đã xóa -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DELETE ScheduleId=1 lần 1 (200) -> DELETE ScheduleId=1 lần 2. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: DELETE ScheduleId=1 lần 1 (200) -> DELETE ScheduleId=1 lần 2; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | Lần 2 trả HTTP 404 Not Found (`Recurring schedule not found.`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 252. NOT-ADMIN-0252 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi PATCH /toggle hoặc POST /run-now trên lịch vừa bị xóa -> từ chối hợp lệ [NOT-ADMIN-0252]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 252 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0252 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Gọi PATCH /toggle hoặc POST /run-now trên lịch vừa bị xóa -> từ chối hợp lệ [NOT-ADMIN-0252] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Gọi PATCH /toggle hoặc POST /run-now trên lịch vừa bị xóa -> từ chối hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DELETE ScheduleId=1 -> gọi tiếp `/1/toggle`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: DELETE ScheduleId=1 -> gọi tiếp `/1/toggle`; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | `/toggle` trả 404 Not Found; worker định kỳ cũng không còn chạy lịch này. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 253. NOT-ADMIN-0253 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch KHÔNG xóa các thông báo lịch sử đã từng gửi tới hộp thư người dùng [NOT-ADMIN-0253]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 253 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0253 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Xóa lịch KHÔNG xóa các thông báo lịch sử đã từng gửi tới hộp thư người dùng [NOT-ADMIN-0253] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Xóa lịch KHÔNG xóa các thông báo lịch sử đã từng gửi tới hộp thư người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: ScheduleId=1 đã `run-now` tạo 3 dòng trong `Notifications` -> DELETE ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: ScheduleId=1 đã `run-now` tạo 3 dòng trong `Notifications` -> DELETE ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lịch bị xóa nhưng 3 thông báo trong hộp thư người dùng vẫn được giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 254. NOT-ADMIN-0254 — DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Cô lập: xóa ScheduleId=1 không ảnh hưởng ScheduleId=2 [NOT-ADMIN-0254]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 254 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0254 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Cô lập: xóa ScheduleId=1 không ảnh hưởng ScheduleId=2 [NOT-ADMIN-0254] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/1`: Cô lập: xóa ScheduleId=1 không ảnh hưởng ScheduleId=2. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1 và ScheduleId=2 -> DELETE 1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1 và ScheduleId=2 -> DELETE 1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; ScheduleId=2 vẫn còn nguyên dữ liệu trong DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 255. NOT-ADMIN-0255 — DELETE /api/notifications/admin/schedules/999999 — Quản lý lịch định kỳ: Xóa scheduleId không tồn tại -> trả 404 Not Found [NOT-ADMIN-0255]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 255 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0255 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/999999 — Quản lý lịch định kỳ: Xóa scheduleId không tồn tại -> trả 404 Not Found [NOT-ADMIN-0255] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/999999`: Xóa scheduleId không tồn tại -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/999999` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/999999`; Seed: DB chỉ có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; `ApiResponse.Fail("Recurring schedule not found.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 256. NOT-ADMIN-0256 — DELETE /api/notifications/admin/schedules/0 — Quản lý lịch định kỳ: Xóa scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0256]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 256 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0256 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/0 — Quản lý lịch định kỳ: Xóa scheduleId = 0 -> trả 404 Not Found [NOT-ADMIN-0256] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/0`: Xóa scheduleId = 0 -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/0` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/0`; Seed: DB có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 257. NOT-ADMIN-0257 — DELETE /api/notifications/admin/schedules/-1 — Quản lý lịch định kỳ: Xóa scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0257]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 257 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0257 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/-1 — Quản lý lịch định kỳ: Xóa scheduleId âm (-1) -> trả 404 Not Found [NOT-ADMIN-0257] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/-1`: Xóa scheduleId âm (-1) -> trả 404 Not Found. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/-1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/-1`; Seed: DB có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 258. NOT-ADMIN-0258 — DELETE /api/notifications/admin/schedules/abc — Quản lý lịch định kỳ: Xóa scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0258]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 258 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0258 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/admin/schedules/abc — Quản lý lịch định kỳ: Xóa scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404 [NOT-ADMIN-0258] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `DELETE /api/notifications/admin/schedules/abc`: Xóa scheduleId chữ `'abc'` không khớp `{scheduleId:int}` -> 404. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB có ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/admin/schedules/abc` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `DELETE /api/notifications/admin/schedules/abc`; Seed: DB có ScheduleId=1; Body: `Không có body`. |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found từ bộ định tuyến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 259. NOT-ADMIN-0259 — PUT /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT `/api/notifications/admin/schedules/1` [NOT-ADMIN-0259]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 259 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0259 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi PUT `/api/notifications/admin/schedules/1` [NOT-ADMIN-0259] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `PUT /api/notifications/admin/schedules/1`: Sai HTTP method: gọi PUT `/api/notifications/admin/schedules/1`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/admin/schedules/1` với dữ liệu: {}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `PUT /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1; Body: `{}`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; lịch không bị sửa hay xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 260. NOT-ADMIN-0260 — POST /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi POST `/api/notifications/admin/schedules/1` [NOT-ADMIN-0260]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 260 |
| 2 | **ID/Mã kiểm thử** | NOT-ADMIN-0260 |
| 3 | **Tên kiểm thử** | POST /api/notifications/admin/schedules/1 — Quản lý lịch định kỳ: Sai HTTP method: gọi POST `/api/notifications/admin/schedules/1` [NOT-ADMIN-0260] |
| 4 | **Mô tả kiểm thử** | Xác minh API quản trị lịch gửi thông báo định kỳ (`NotificationSchedules`) trên `POST /api/notifications/admin/schedules/1`: Sai HTTP method: gọi POST `/api/notifications/admin/schedules/1`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed ScheduleId=1. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/admin/schedules/1` với dữ liệu: {}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu bảng `NotificationSchedules`, `Notifications` và spy SignalR/FCM/SMTP. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin 9001; Request: `POST /api/notifications/admin/schedules/1`; Seed: Seed ScheduleId=1; Body: `{}`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController (AdminSchedules); NotificationApplicationService (Get/Create/Toggle/Delete/DispatchScheduleAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |
