# E2E-PUSH — Hành trình đăng ký Device Token, Admin Broadcast, Lịch gửi định kỳ & khử trùng thông báo 3 kênh (SignalR + FCM + REST)

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `NotificationDropdown`, `firebaseMessaging.js`, `AdminNotificationsTab` -> Gateway (`/api/notifications`, `/hub/notifications`) -> `notification-service:5007` (`FirebasePushDispatcher`, `NotificationsHub`, `RecurringNotificationWorker`, `SubscriptionReminderWorker`)
- **Mã nguồn đối chiếu:** `frontend/src/components/common/navbar/NotificationDropdown.jsx`, `frontend/src/services/firebaseMessaging.js`, `services/notification/Services/NotificationApplicationService.cs`
- **Fixture & Topo kiểm thử:** Upsert token khi đổi user trên cùng trình duyệt, tự cắt tỉa token chết (`UNREGISTERED`), khử trùng `seenIdsRef`, chạy lịch định kỳ `run-now`/tự động và gỡ token an toàn trước khi xóa JWT lúc Logout.
- **Tổng số test case:** **100** (`Critical`: 70 · `Major`: 30 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-PUSH-0001` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0001] | Critical | Untested |
| 2 | `E2E-PUSH-0002` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0002] | Critical | Untested |
| 3 | `E2E-PUSH-0003` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0003] | Critical | Untested |
| 4 | `E2E-PUSH-0004` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0004] | Critical | Untested |
| 5 | `E2E-PUSH-0005` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0005] | Critical | Untested |
| 6 | `E2E-PUSH-0006` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0006] | Critical | Untested |
| 7 | `E2E-PUSH-0007` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0007] | Critical | Untested |
| 8 | `E2E-PUSH-0008` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0008] | Critical | Untested |
| 9 | `E2E-PUSH-0009` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0009] | Critical | Untested |
| 10 | `E2E-PUSH-0010` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0010] | Critical | Untested |
| 11 | `E2E-PUSH-0011` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0011] | Critical | Untested |
| 12 | `E2E-PUSH-0012` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0012] | Critical | Untested |
| 13 | `E2E-PUSH-0013` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0013] | Critical | Untested |
| 14 | `E2E-PUSH-0014` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0014] | Critical | Untested |
| 15 | `E2E-PUSH-0015` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0015] | Critical | Untested |
| 16 | `E2E-PUSH-0016` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0016] | Critical | Untested |
| 17 | `E2E-PUSH-0017` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0017] | Critical | Untested |
| 18 | `E2E-PUSH-0018` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0018] | Critical | Untested |
| 19 | `E2E-PUSH-0019` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0019] | Critical | Untested |
| 20 | `E2E-PUSH-0020` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0020] | Critical | Untested |
| 21 | `E2E-PUSH-0021` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0021] | Critical | Untested |
| 22 | `E2E-PUSH-0022` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0022] | Critical | Untested |
| 23 | `E2E-PUSH-0023` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0023] | Critical | Untested |
| 24 | `E2E-PUSH-0024` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0024] | Critical | Untested |
| 25 | `E2E-PUSH-0025` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0025] | Critical | Untested |
| 26 | `E2E-PUSH-0026` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0026] | Critical | Untested |
| 27 | `E2E-PUSH-0027` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0027] | Critical | Untested |
| 28 | `E2E-PUSH-0028` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0028] | Critical | Untested |
| 29 | `E2E-PUSH-0029` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0029] | Critical | Untested |
| 30 | `E2E-PUSH-0030` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0030] | Critical | Untested |
| 31 | `E2E-PUSH-0031` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0031] | Critical | Untested |
| 32 | `E2E-PUSH-0032` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0032] | Critical | Untested |
| 33 | `E2E-PUSH-0033` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0033] | Critical | Untested |
| 34 | `E2E-PUSH-0034` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0034] | Critical | Untested |
| 35 | `E2E-PUSH-0035` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0035] | Critical | Untested |
| 36 | `E2E-PUSH-0036` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0036] | Critical | Untested |
| 37 | `E2E-PUSH-0037` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0037] | Critical | Untested |
| 38 | `E2E-PUSH-0038` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0038] | Critical | Untested |
| 39 | `E2E-PUSH-0039` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0039] | Critical | Untested |
| 40 | `E2E-PUSH-0040` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0040] | Critical | Untested |
| 41 | `E2E-PUSH-0041` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0041] | Major | Untested |
| 42 | `E2E-PUSH-0042` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0042] | Major | Untested |
| 43 | `E2E-PUSH-0043` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0043] | Major | Untested |
| 44 | `E2E-PUSH-0044` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0044] | Major | Untested |
| 45 | `E2E-PUSH-0045` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0045] | Major | Untested |
| 46 | `E2E-PUSH-0046` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0046] | Major | Untested |
| 47 | `E2E-PUSH-0047` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0047] | Major | Untested |
| 48 | `E2E-PUSH-0048` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0048] | Major | Untested |
| 49 | `E2E-PUSH-0049` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0049] | Major | Untested |
| 50 | `E2E-PUSH-0050` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0050] | Major | Untested |
| 51 | `E2E-PUSH-0051` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0051] | Major | Untested |
| 52 | `E2E-PUSH-0052` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0052] | Major | Untested |
| 53 | `E2E-PUSH-0053` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0053] | Major | Untested |
| 54 | `E2E-PUSH-0054` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0054] | Major | Untested |
| 55 | `E2E-PUSH-0055` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0055] | Major | Untested |
| 56 | `E2E-PUSH-0056` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0056] | Critical | Untested |
| 57 | `E2E-PUSH-0057` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0057] | Critical | Untested |
| 58 | `E2E-PUSH-0058` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0058] | Critical | Untested |
| 59 | `E2E-PUSH-0059` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0059] | Critical | Untested |
| 60 | `E2E-PUSH-0060` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0060] | Critical | Untested |
| 61 | `E2E-PUSH-0061` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0061] | Critical | Untested |
| 62 | `E2E-PUSH-0062` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0062] | Critical | Untested |
| 63 | `E2E-PUSH-0063` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0063] | Critical | Untested |
| 64 | `E2E-PUSH-0064` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0064] | Critical | Untested |
| 65 | `E2E-PUSH-0065` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0065] | Critical | Untested |
| 66 | `E2E-PUSH-0066` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0066] | Critical | Untested |
| 67 | `E2E-PUSH-0067` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0067] | Critical | Untested |
| 68 | `E2E-PUSH-0068` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0068] | Critical | Untested |
| 69 | `E2E-PUSH-0069` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0069] | Critical | Untested |
| 70 | `E2E-PUSH-0070` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0070] | Critical | Untested |
| 71 | `E2E-PUSH-0071` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0071] | Critical | Untested |
| 72 | `E2E-PUSH-0072` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0072] | Critical | Untested |
| 73 | `E2E-PUSH-0073` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0073] | Critical | Untested |
| 74 | `E2E-PUSH-0074` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0074] | Critical | Untested |
| 75 | `E2E-PUSH-0075` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0075] | Critical | Untested |
| 76 | `E2E-PUSH-0076` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0076] | Major | Untested |
| 77 | `E2E-PUSH-0077` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0077] | Major | Untested |
| 78 | `E2E-PUSH-0078` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0078] | Major | Untested |
| 79 | `E2E-PUSH-0079` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0079] | Major | Untested |
| 80 | `E2E-PUSH-0080` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0080] | Major | Untested |
| 81 | `E2E-PUSH-0081` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0081] | Major | Untested |
| 82 | `E2E-PUSH-0082` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0082] | Major | Untested |
| 83 | `E2E-PUSH-0083` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0083] | Major | Untested |
| 84 | `E2E-PUSH-0084` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0084] | Major | Untested |
| 85 | `E2E-PUSH-0085` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0085] | Major | Untested |
| 86 | `E2E-PUSH-0086` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0086] | Critical | Untested |
| 87 | `E2E-PUSH-0087` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0087] | Critical | Untested |
| 88 | `E2E-PUSH-0088` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0088] | Critical | Untested |
| 89 | `E2E-PUSH-0089` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0089] | Critical | Untested |
| 90 | `E2E-PUSH-0090` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0090] | Critical | Untested |
| 91 | `E2E-PUSH-0091` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0091] | Critical | Untested |
| 92 | `E2E-PUSH-0092` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0092] | Critical | Untested |
| 93 | `E2E-PUSH-0093` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0093] | Critical | Untested |
| 94 | `E2E-PUSH-0094` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0094] | Critical | Untested |
| 95 | `E2E-PUSH-0095` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0095] | Critical | Untested |
| 96 | `E2E-PUSH-0096` | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0096] | Major | Untested |
| 97 | `E2E-PUSH-0097` | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0097] | Major | Untested |
| 98 | `E2E-PUSH-0098` | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0098] | Major | Untested |
| 99 | `E2E-PUSH-0099` | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0099] | Major | Untested |
| 100 | `E2E-PUSH-0100` | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-PUSH-0001 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0001 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) (Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `notification-service` lưu FCM token gắn với `UserId` hiện tại; `localStorage.jamesthew_fcm_token` được ghi nhận. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 2. E2E-PUSH-0002 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0002 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) (Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `notification-service` lưu FCM token gắn với `UserId` hiện tại; `localStorage.jamesthew_fcm_token` được ghi nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 3. E2E-PUSH-0003 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0003 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) (Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `notification-service` lưu FCM token gắn với `UserId` hiện tại; `localStorage.jamesthew_fcm_token` được ghi nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 4. E2E-PUSH-0004 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0004 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) (Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`)': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `notification-service` lưu FCM token gắn với `UserId` hiện tại; `localStorage.jamesthew_fcm_token` được ghi nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 5. E2E-PUSH-0005 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0005 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) [E2E-PUSH-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`) (Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Member cấp quyền Notification.permission='granted' và bấm Enable Push trong NotificationDropdown |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Tải cấu hình Web Push động (`GET /api/notifications/push-config`) -> Đăng ký Service Worker `/firebase-messaging-sw.js` -> Lưu Device Token (`POST /api/notifications/device-tokens`, `platform='WEB'`)': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `notification-service` lưu FCM token gắn với `UserId` hiện tại; `localStorage.jamesthew_fcm_token` được ghi nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 6. E2E-PUSH-0006 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0006 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn (User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Device token được cập nhật sang `UserId` của User B (User A không còn nhận nhầm push trên thiết bị đó!). Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 7. E2E-PUSH-0007 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0007 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn (User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Device token được cập nhật sang `UserId` của User B (User A không còn nhận nhầm push trên thiết bị đó!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 8. E2E-PUSH-0008 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0008 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn (User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Device token được cập nhật sang `UserId` của User B (User A không còn nhận nhầm push trên thiết bị đó!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 9. E2E-PUSH-0009 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0009 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn (User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Device token được cập nhật sang `UserId` của User B (User A không còn nhận nhầm push trên thiết bị đó!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 10. E2E-PUSH-0010 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0010 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn [E2E-PUSH-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn (User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); User A đăng xuất -> User B đăng nhập trên cùng trình duyệt và đăng ký token |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Đăng ký lại cùng một FCM token (Upsert / Chuyển tài khoản trên cùng trình duyệt) không tạo bản ghi trùng và chuyển quyền sở hữu token an toàn': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Device token được cập nhật sang `UserId` của User B (User A không còn nhận nhầm push trên thiết bị đó!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 11. E2E-PUSH-0011 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0011 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` (title='Weekend Truffle Masterclass', actionUrl='/recipes') qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); title='Weekend Truffle Masterclass', actionUrl='/recipes' |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Lưu bản ghi inbox cho đúng tập người nhận mục tiêu; đồng thời đẩy tức thì qua cả SignalR `/hub/notifications` lẫn `FirebasePushDispatcher`. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 12. E2E-PUSH-0012 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0012 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` (title='Weekend Truffle Masterclass', actionUrl='/recipes') qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); title='Weekend Truffle Masterclass', actionUrl='/recipes' |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Lưu bản ghi inbox cho đúng tập người nhận mục tiêu; đồng thời đẩy tức thì qua cả SignalR `/hub/notifications` lẫn `FirebasePushDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 13. E2E-PUSH-0013 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0013 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` (title='Weekend Truffle Masterclass', actionUrl='/recipes') qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); title='Weekend Truffle Masterclass', actionUrl='/recipes' |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Lưu bản ghi inbox cho đúng tập người nhận mục tiêu; đồng thời đẩy tức thì qua cả SignalR `/hub/notifications` lẫn `FirebasePushDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 14. E2E-PUSH-0014 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0014 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` (title='Weekend Truffle Masterclass', actionUrl='/recipes') qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); title='Weekend Truffle Masterclass', actionUrl='/recipes' |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Lưu bản ghi inbox cho đúng tập người nhận mục tiêu; đồng thời đẩy tức thì qua cả SignalR `/hub/notifications` lẫn `FirebasePushDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 15. E2E-PUSH-0015 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0015 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` [E2E-PUSH-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications` (title='Weekend Truffle Masterclass', actionUrl='/recipes') qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); title='Weekend Truffle Masterclass', actionUrl='/recipes' |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Admin gửi thông báo Broadcast (`POST /api/notifications/admin/broadcast`) tới nhóm đối tượng (`ALL` / `ACTIVE_SUBSCRIBERS` / `CHEFS`) từ `/admin?tab=notifications`': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Lưu bản ghi inbox cho đúng tập người nhận mục tiêu; đồng thời đẩy tức thì qua cả SignalR `/hub/notifications` lẫn `FirebasePushDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 16. E2E-PUSH-0016 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0016 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` (Broadcast thông báo `notificationId=950` khi tab đang mở foreground) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Broadcast thông báo `notificationId=950` khi tab đang mở foreground |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `NotificationDropdown` chỉ hiển thị ĐÚNG 1 dòng thông báo 950, `unreadCount` chỉ tăng +1 và hiện đúng 1 `liveToast`! Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 17. E2E-PUSH-0017 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0017 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` (Broadcast thông báo `notificationId=950` khi tab đang mở foreground) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Broadcast thông báo `notificationId=950` khi tab đang mở foreground |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `NotificationDropdown` chỉ hiển thị ĐÚNG 1 dòng thông báo 950, `unreadCount` chỉ tăng +1 và hiện đúng 1 `liveToast`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 18. E2E-PUSH-0018 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0018 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` (Broadcast thông báo `notificationId=950` khi tab đang mở foreground) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Broadcast thông báo `notificationId=950` khi tab đang mở foreground |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `NotificationDropdown` chỉ hiển thị ĐÚNG 1 dòng thông báo 950, `unreadCount` chỉ tăng +1 và hiện đúng 1 `liveToast`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 19. E2E-PUSH-0019 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0019 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` (Broadcast thông báo `notificationId=950` khi tab đang mở foreground) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Broadcast thông báo `notificationId=950` khi tab đang mở foreground |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `NotificationDropdown` chỉ hiển thị ĐÚNG 1 dòng thông báo 950, `unreadCount` chỉ tăng +1 và hiện đúng 1 `liveToast`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 20. E2E-PUSH-0020 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0020 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` [E2E-PUSH-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary` (Broadcast thông báo `notificationId=950` khi tab đang mở foreground) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Broadcast thông báo `notificationId=950` khi tab đang mở foreground |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Khử trùng lặp 3 kênh trên `NotificationDropdown` (`seenIdsRef`): Cùng 1 thông báo đến đồng thời qua SignalR, Foreground FCM `onMessage` và REST `/api/notifications/summary`': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `NotificationDropdown` chỉ hiển thị ĐÚNG 1 dòng thông báo 950, `unreadCount` chỉ tăng +1 và hiện đúng 1 `liveToast`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 21. E2E-PUSH-0021 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0021 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang (User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5 |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `NotificationDbContext` lưu `IsRead=true`; sau F5 gọi `/api/notifications/summary` vẫn giữ `unreadCount=0`. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 22. E2E-PUSH-0022 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0022 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang (User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5 |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `NotificationDbContext` lưu `IsRead=true`; sau F5 gọi `/api/notifications/summary` vẫn giữ `unreadCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 23. E2E-PUSH-0023 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0023 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang (User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5 |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `NotificationDbContext` lưu `IsRead=true`; sau F5 gọi `/api/notifications/summary` vẫn giữ `unreadCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 24. E2E-PUSH-0024 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0024 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang (User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5 |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `NotificationDbContext` lưu `IsRead=true`; sau F5 gọi `/api/notifications/summary` vẫn giữ `unreadCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 25. E2E-PUSH-0025 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0025 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang [E2E-PUSH-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang (User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); User có 4 unread -> đọc 1 tin (còn 3) -> Mark all as read (còn 0) -> F5 |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Đánh dấu đã đọc 1 thông báo (`PUT /api/notifications/{id}/read`) và đọc tất cả (`PUT /api/notifications/read-all`) đồng bộ bền vững sau khi F5 tải lại trang': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `NotificationDbContext` lưu `IsRead=true`; sau F5 gọi `/api/notifications/summary` vẫn giữ `unreadCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 26. E2E-PUSH-0026 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0026 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B (Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `notification-service` lọc theo `UserId` từ JWT -> trả `404 Not Found` (hoặc `403`); trạng thái chưa đọc của Member B nguyên vẹn. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 27. E2E-PUSH-0027 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0027 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B (Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `notification-service` lọc theo `UserId` từ JWT -> trả `404 Not Found` (hoặc `403`); trạng thái chưa đọc của Member B nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 28. E2E-PUSH-0028 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0028 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B (Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `notification-service` lọc theo `UserId` từ JWT -> trả `404 Not Found` (hoặc `403`); trạng thái chưa đọc của Member B nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 29. E2E-PUSH-0029 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0029 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B (Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `notification-service` lọc theo `UserId` từ JWT -> trả `404 Not Found` (hoặc `403`); trạng thái chưa đọc của Member B nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 30. E2E-PUSH-0030 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0030 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B [E2E-PUSH-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B (Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Member A gọi PUT `/api/notifications/{notifIdOfB}/read` qua Gateway |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Chống IDOR hộp thư thông báo: Member A không thể đọc hoặc đánh dấu đã đọc (`PUT /api/notifications/{idOfMemberB}/read`) thông báo của Member B': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `notification-service` lọc theo `UserId` từ JWT -> trả `404 Not Found` (hoặc `403`); trạng thái chưa đọc của Member B nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 31. E2E-PUSH-0031 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0031 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) (Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection` |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `run-now` phát thông báo ngay lập tức và cập nhật `LastRunAt`; `toggle` tạm dừng không cho worker tự phát; `DELETE` gỡ sạch lịch. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 32. E2E-PUSH-0032 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0032 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) (Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection` |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `run-now` phát thông báo ngay lập tức và cập nhật `LastRunAt`; `toggle` tạm dừng không cho worker tự phát; `DELETE` gỡ sạch lịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 33. E2E-PUSH-0033 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0033 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) (Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection` |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `run-now` phát thông báo ngay lập tức và cập nhật `LastRunAt`; `toggle` tạm dừng không cho worker tự phát; `DELETE` gỡ sạch lịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 34. E2E-PUSH-0034 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0034 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) (Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection` |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`)': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `run-now` phát thông báo ngay lập tức và cập nhật `LastRunAt`; `toggle` tạm dừng không cho worker tự phát; `DELETE` gỡ sạch lịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 35. E2E-PUSH-0035 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0035 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) [E2E-PUSH-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`) (Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Thao tác trọn vòng đời trên `AdminRecurringSchedulesSection` |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Admin tạo Lịch gửi thông báo định kỳ (`POST /api/notifications/admin/schedules`), Bật/Tắt (`PATCH .../toggle`), Chạy ngay (`POST .../run-now`) và Xóa (`DELETE`)': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `run-now` phát thông báo ngay lập tức và cập nhật `LastRunAt`; `toggle` tạm dừng không cho worker tự phát; `DELETE` gỡ sạch lịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 36. E2E-PUSH-0036 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0036 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) (Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Thông báo được phát đúng 1 lần cho kỳ hạn đó và `NextRunAt` được đẩy sang kỳ tiếp theo (không phát lặp liên tục mỗi vòng lặp!). Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 37. E2E-PUSH-0037 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0037 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) (Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Thông báo được phát đúng 1 lần cho kỳ hạn đó và `NextRunAt` được đẩy sang kỳ tiếp theo (không phát lặp liên tục mỗi vòng lặp!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 38. E2E-PUSH-0038 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0038 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) (Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Thông báo được phát đúng 1 lần cho kỳ hạn đó và `NextRunAt` được đẩy sang kỳ tiếp theo (không phát lặp liên tục mỗi vòng lặp!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 39. E2E-PUSH-0039 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0039 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) (Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`)': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Thông báo được phát đúng 1 lần cho kỳ hạn đó và `NextRunAt` được đẩy sang kỳ tiếp theo (không phát lặp liên tục mỗi vòng lặp!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 40. E2E-PUSH-0040 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0040 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) [E2E-PUSH-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`) (Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Seed lịch định kỳ đến hạn -> chờ chu kỳ quét worker |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Background Worker `RecurringNotificationWorker` tự động quét và phát thông báo khi lịch định kỳ đến hạn (`NextRunAt <= UtcNow`)': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Thông báo được phát đúng 1 lần cho kỳ hạn đó và `NextRunAt` được đẩy sang kỳ tiếp theo (không phát lặp liên tục mỗi vòng lặp!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 41. E2E-PUSH-0041 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0041 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc (Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Member nhận đúng 1 thông báo nhắc gia hạn dẫn tới `/profile` kèm email/push theo cấu hình. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 42. E2E-PUSH-0042 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0042 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc (Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Member nhận đúng 1 thông báo nhắc gia hạn dẫn tới `/profile` kèm email/push theo cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 43. E2E-PUSH-0043 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0043 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc (Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Member nhận đúng 1 thông báo nhắc gia hạn dẫn tới `/profile` kèm email/push theo cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 44. E2E-PUSH-0044 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0044 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc (Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Member nhận đúng 1 thông báo nhắc gia hạn dẫn tới `/profile` kèm email/push theo cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 45. E2E-PUSH-0045 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0045 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc [E2E-PUSH-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc (Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Seed Member có `SubscriptionEndUtc` nằm trong ngưỡng nhắc hạn |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Background Worker `SubscriptionReminderWorker` tự động nhắc hạn cho các Member có gói VIP sắp hết hạn mà không gửi lặp trong cùng cửa sổ nhắc': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Member nhận đúng 1 thông báo nhắc gia hạn dẫn tới `/profile` kèm email/push theo cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 46. E2E-PUSH-0046 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0046 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM (Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: 2 thiết bị còn lại vẫn nhận push thành công; bản ghi token hỏng tự động bị xóa khỏi `NotificationDbContext` để không gửi thừa ở các đợt sau. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 47. E2E-PUSH-0047 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0047 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM (Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: 2 thiết bị còn lại vẫn nhận push thành công; bản ghi token hỏng tự động bị xóa khỏi `NotificationDbContext` để không gửi thừa ở các đợt sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 48. E2E-PUSH-0048 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0048 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM (Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: 2 thiết bị còn lại vẫn nhận push thành công; bản ghi token hỏng tự động bị xóa khỏi `NotificationDbContext` để không gửi thừa ở các đợt sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 49. E2E-PUSH-0049 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0049 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM (Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: 2 thiết bị còn lại vẫn nhận push thành công; bản ghi token hỏng tự động bị xóa khỏi `NotificationDbContext` để không gửi thừa ở các đợt sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 50. E2E-PUSH-0050 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0050 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM [E2E-PUSH-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM (Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Mock FCM transport trả lỗi token không còn tồn tại cho 1 trong 3 thiết bị của user |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Tự động cắt tỉa (Auto-Prune) Device Token chết/unregistered khi `FirebasePushDispatcher` nhận mã lỗi `UNREGISTERED` / `INVALID_ARGUMENT` từ FCM': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: 2 thiết bị còn lại vẫn nhận push thành công; bản ghi token hỏng tự động bị xóa khỏi `NotificationDbContext` để không gửi thừa ở các đợt sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 51. E2E-PUSH-0051 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0051 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) (Chạy với Firebase test double vs cấu hình rỗng) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Chạy với Firebase test double vs cấu hình rỗng |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: `AdminNotificationsTab` hiển thị minh bạch trạng thái kết nối FCM/Web Push; khi FCM tắt, Broadcast in-app + SignalR vẫn hoạt động 100%. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 52. E2E-PUSH-0052 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0052 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) (Chạy với Firebase test double vs cấu hình rỗng) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Chạy với Firebase test double vs cấu hình rỗng |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: `AdminNotificationsTab` hiển thị minh bạch trạng thái kết nối FCM/Web Push; khi FCM tắt, Broadcast in-app + SignalR vẫn hoạt động 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 53. E2E-PUSH-0053 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0053 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) (Chạy với Firebase test double vs cấu hình rỗng) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Chạy với Firebase test double vs cấu hình rỗng |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: `AdminNotificationsTab` hiển thị minh bạch trạng thái kết nối FCM/Web Push; khi FCM tắt, Broadcast in-app + SignalR vẫn hoạt động 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 54. E2E-PUSH-0054 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0054 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) (Chạy với Firebase test double vs cấu hình rỗng) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Chạy với Firebase test double vs cấu hình rỗng |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode)': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: `AdminNotificationsTab` hiển thị minh bạch trạng thái kết nối FCM/Web Push; khi FCM tắt, Broadcast in-app + SignalR vẫn hoạt động 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 55. E2E-PUSH-0055 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0055 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) [E2E-PUSH-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode) (Chạy với Firebase test double vs cấu hình rỗng) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Chạy với Firebase test double vs cấu hình rỗng |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Kiểm tra trạng thái cấu hình Push của Admin (`GET /api/notifications/admin/push-status`) khi Firebase đã cấu hình vs chưa cấu hình (degraded in-app + SignalR mode)': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: `AdminNotificationsTab` hiển thị minh bạch trạng thái kết nối FCM/Web Push; khi FCM tắt, Broadcast in-app + SignalR vẫn hoạt động 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 56. E2E-PUSH-0056 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0056 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) (Browser kết nối `/hub/notifications` kèm `accessTokenFactory`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Browser kết nối `/hub/notifications` kèm `accessTokenFactory` |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Kết nối bắt tay thành công vào `notification-cluster:5007` (`NotificationsHub`), xác thực JWT chuẩn xác và chỉ nhận tin của đúng `UserId` mình. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 57. E2E-PUSH-0057 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0057 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) (Browser kết nối `/hub/notifications` kèm `accessTokenFactory`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Browser kết nối `/hub/notifications` kèm `accessTokenFactory` |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Kết nối bắt tay thành công vào `notification-cluster:5007` (`NotificationsHub`), xác thực JWT chuẩn xác và chỉ nhận tin của đúng `UserId` mình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 58. E2E-PUSH-0058 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0058 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) (Browser kết nối `/hub/notifications` kèm `accessTokenFactory`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Browser kết nối `/hub/notifications` kèm `accessTokenFactory` |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Kết nối bắt tay thành công vào `notification-cluster:5007` (`NotificationsHub`), xác thực JWT chuẩn xác và chỉ nhận tin của đúng `UserId` mình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 59. E2E-PUSH-0059 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0059 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) (Browser kết nối `/hub/notifications` kèm `accessTokenFactory`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Browser kết nối `/hub/notifications` kèm `accessTokenFactory` |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`)': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Kết nối bắt tay thành công vào `notification-cluster:5007` (`NotificationsHub`), xác thực JWT chuẩn xác và chỉ nhận tin của đúng `UserId` mình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 60. E2E-PUSH-0060 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0060 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) [E2E-PUSH-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`) (Browser kết nối `/hub/notifications` kèm `accessTokenFactory`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Browser kết nối `/hub/notifications` kèm `accessTokenFactory` |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Định tuyến WebSocket SignalR `/hub/notifications` qua YARP Gateway (`notification-hub-route` `Order: -1/-2` ghi đè `signalr-route` cũ của `backend`)': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Kết nối bắt tay thành công vào `notification-cluster:5007` (`NotificationsHub`), xác thực JWT chuẩn xác và chỉ nhận tin của đúng `UserId` mình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 61. E2E-PUSH-0061 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0061 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo (Kết nối WebSocket không token hoặc token sai chữ ký) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Kết nối WebSocket không token hoặc token sai chữ ký |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Handshake/hub auth từ chối `401 Unauthorized`; không thể nghe lén kênh thông báo. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 62. E2E-PUSH-0062 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0062 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo (Kết nối WebSocket không token hoặc token sai chữ ký) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Kết nối WebSocket không token hoặc token sai chữ ký |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Handshake/hub auth từ chối `401 Unauthorized`; không thể nghe lén kênh thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 63. E2E-PUSH-0063 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0063 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo (Kết nối WebSocket không token hoặc token sai chữ ký) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Kết nối WebSocket không token hoặc token sai chữ ký |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Handshake/hub auth từ chối `401 Unauthorized`; không thể nghe lén kênh thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 64. E2E-PUSH-0064 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0064 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo (Kết nối WebSocket không token hoặc token sai chữ ký) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Kết nối WebSocket không token hoặc token sai chữ ký |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Handshake/hub auth từ chối `401 Unauthorized`; không thể nghe lén kênh thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 65. E2E-PUSH-0065 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0065 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo [E2E-PUSH-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo (Kết nối WebSocket không token hoặc token sai chữ ký) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Kết nối WebSocket không token hoặc token sai chữ ký |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Từ chối kết nối `/hub/notifications` khi thiếu JWT hoặc JWT hết hạn/giả mạo': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Handshake/hub auth từ chối `401 Unauthorized`; không thể nghe lén kênh thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 66. E2E-PUSH-0066 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0066 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary (Ngắt mạng client -> Admin broadcast -> bật lại mạng client) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Ngắt mạng client -> Admin broadcast -> bật lại mạng client |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Callback `onReconnected` trên `NotificationDropdown` tự đồng bộ từ `/api/notifications/summary`, kéo đủ thông báo bị lỡ về hộp thư. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 67. E2E-PUSH-0067 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0067 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary (Ngắt mạng client -> Admin broadcast -> bật lại mạng client) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Ngắt mạng client -> Admin broadcast -> bật lại mạng client |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Callback `onReconnected` trên `NotificationDropdown` tự đồng bộ từ `/api/notifications/summary`, kéo đủ thông báo bị lỡ về hộp thư. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 68. E2E-PUSH-0068 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0068 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary (Ngắt mạng client -> Admin broadcast -> bật lại mạng client) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Ngắt mạng client -> Admin broadcast -> bật lại mạng client |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Callback `onReconnected` trên `NotificationDropdown` tự đồng bộ từ `/api/notifications/summary`, kéo đủ thông báo bị lỡ về hộp thư. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 69. E2E-PUSH-0069 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0069 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary (Ngắt mạng client -> Admin broadcast -> bật lại mạng client) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Ngắt mạng client -> Admin broadcast -> bật lại mạng client |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Callback `onReconnected` trên `NotificationDropdown` tự đồng bộ từ `/api/notifications/summary`, kéo đủ thông báo bị lỡ về hộp thư. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 70. E2E-PUSH-0070 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0070 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary [E2E-PUSH-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary (Ngắt mạng client -> Admin broadcast -> bật lại mạng client) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Ngắt mạng client -> Admin broadcast -> bật lại mạng client |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Hòa giải thông báo bị lỡ khi rớt mạng WebSocket: Mất mạng 10s (trong lúc Admin gửi Broadcast) -> mạng có lại -> `onReconnected` gọi lại REST summary': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Callback `onReconnected` trên `NotificationDropdown` tự đồng bộ từ `/api/notifications/summary`, kéo đủ thông báo bị lỡ về hộp thư. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 71. E2E-PUSH-0071 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0071 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất (User A bật push -> Logout -> Admin gửi broadcast cho User A) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); User A bật push -> Logout -> Admin gửi broadcast cho User A |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Token đã bị xóa khỏi `NotificationDbContext` lúc Logout nên trình duyệt không nhận push trái phép sau khi đăng xuất. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 72. E2E-PUSH-0072 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0072 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất (User A bật push -> Logout -> Admin gửi broadcast cho User A) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); User A bật push -> Logout -> Admin gửi broadcast cho User A |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Token đã bị xóa khỏi `NotificationDbContext` lúc Logout nên trình duyệt không nhận push trái phép sau khi đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 73. E2E-PUSH-0073 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0073 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất (User A bật push -> Logout -> Admin gửi broadcast cho User A) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); User A bật push -> Logout -> Admin gửi broadcast cho User A |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Token đã bị xóa khỏi `NotificationDbContext` lúc Logout nên trình duyệt không nhận push trái phép sau khi đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 74. E2E-PUSH-0074 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0074 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất (User A bật push -> Logout -> Admin gửi broadcast cho User A) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); User A bật push -> Logout -> Admin gửi broadcast cho User A |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Token đã bị xóa khỏi `NotificationDbContext` lúc Logout nên trình duyệt không nhận push trái phép sau khi đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 75. E2E-PUSH-0075 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0075 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất [E2E-PUSH-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất (User A bật push -> Logout -> Admin gửi broadcast cho User A) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); User A bật push -> Logout -> Admin gửi broadcast cho User A |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Gỡ đăng ký Device Token khi Logout (`DELETE /api/notifications/device-tokens?token=...`): không còn nhận push của tài khoản cũ sau khi đã đăng xuất': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Token đã bị xóa khỏi `NotificationDbContext` lúc Logout nên trình duyệt không nhận push trái phép sau khi đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 76. E2E-PUSH-0076 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0076 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member (Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101 |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Khi có thông báo mới, `FirebasePushDispatcher` gửi tới cả 2 thiết bị Web và Android của User 101. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 77. E2E-PUSH-0077 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0077 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member (Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101 |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Khi có thông báo mới, `FirebasePushDispatcher` gửi tới cả 2 thiết bị Web và Android của User 101. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 78. E2E-PUSH-0078 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0078 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member (Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101 |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Khi có thông báo mới, `FirebasePushDispatcher` gửi tới cả 2 thiết bị Web và Android của User 101. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 79. E2E-PUSH-0079 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0079 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member (Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101 |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Khi có thông báo mới, `FirebasePushDispatcher` gửi tới cả 2 thiết bị Web và Android của User 101. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 80. E2E-PUSH-0080 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0080 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member [E2E-PUSH-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member (Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Đăng ký 1 token `platform='WEB'` và 1 token `platform='ANDROID'` cho User 101 |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Hỗ trợ đa nền tảng Device Token (`WEB` từ React SPA và `ANDROID` từ ứng dụng Kotlin mobile) cho cùng một tài khoản Member': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Khi có thông báo mới, `FirebasePushDispatcher` gửi tới cả 2 thiết bị Web và Android của User 101. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 81. E2E-PUSH-0081 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0081 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo (Mở trang lần đầu ở trạng thái `Notification.permission === 'default'`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Mở trang lần đầu ở trạng thái `Notification.permission === 'default'` |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Tuân thủ chuẩn UX trình duyệt: không ép bật popup permission ngay khi tải trang. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 82. E2E-PUSH-0082 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0082 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo (Mở trang lần đầu ở trạng thái `Notification.permission === 'default'`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Mở trang lần đầu ở trạng thái `Notification.permission === 'default'` |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Tuân thủ chuẩn UX trình duyệt: không ép bật popup permission ngay khi tải trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 83. E2E-PUSH-0083 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0083 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo (Mở trang lần đầu ở trạng thái `Notification.permission === 'default'`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Mở trang lần đầu ở trạng thái `Notification.permission === 'default'` |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Tuân thủ chuẩn UX trình duyệt: không ép bật popup permission ngay khi tải trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 84. E2E-PUSH-0084 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0084 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo (Mở trang lần đầu ở trạng thái `Notification.permission === 'default'`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Mở trang lần đầu ở trạng thái `Notification.permission === 'default'` |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Tuân thủ chuẩn UX trình duyệt: không ép bật popup permission ngay khi tải trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 85. E2E-PUSH-0085 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0085 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo [E2E-PUSH-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo (Mở trang lần đầu ở trạng thái `Notification.permission === 'default'`) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Mở trang lần đầu ở trạng thái `Notification.permission === 'default'` |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Không tự động bật hộp thoại xin quyền trình duyệt (`askPermission: false`) khi người dùng chưa chủ động bấm nút bật thông báo': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Tuân thủ chuẩn UX trình duyệt: không ép bật popup permission ngay khi tải trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 86. E2E-PUSH-0086 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0086 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend (Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: Backend từ chối hoặc Frontend `getSafeInternalPath` vô hiệu hóa link độc hại, bảo vệ người dùng khỏi phishing/XSS. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 87. E2E-PUSH-0087 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0087 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend (Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: Backend từ chối hoặc Frontend `getSafeInternalPath` vô hiệu hóa link độc hại, bảo vệ người dùng khỏi phishing/XSS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 88. E2E-PUSH-0088 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0088 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend (Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: Backend từ chối hoặc Frontend `getSafeInternalPath` vô hiệu hóa link độc hại, bảo vệ người dùng khỏi phishing/XSS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 89. E2E-PUSH-0089 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0089 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend (Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: Backend từ chối hoặc Frontend `getSafeInternalPath` vô hiệu hóa link độc hại, bảo vệ người dùng khỏi phishing/XSS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 90. E2E-PUSH-0090 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0090 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend [E2E-PUSH-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend (Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Thử gửi `actionUrl` ngoại lai trong broadcast hoặc giả lập payload |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Chặn URL điều hướng độc hại (`actionUrl='//evil.com'` hoặc `'javascript:alert(1)'`) trong thông báo ở cả tầng Validation Backend lẫn `getSafeInternalPath` trên Frontend': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: Backend từ chối hoặc Frontend `getSafeInternalPath` vô hiệu hóa link độc hại, bảo vệ người dùng khỏi phishing/XSS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 91. E2E-PUSH-0091 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0091 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF (Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: 100% nhận `403 Forbidden`; không thể phát thông báo giả mạo từ tài khoản thường. Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 92. E2E-PUSH-0092 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0092 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF (Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: 100% nhận `403 Forbidden`; không thể phát thông báo giả mạo từ tài khoản thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 93. E2E-PUSH-0093 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0093 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF (Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: 100% nhận `403 Forbidden`; không thể phát thông báo giả mạo từ tài khoản thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 94. E2E-PUSH-0094 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0094 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF (Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: 100% nhận `403 Forbidden`; không thể phát thông báo giả mạo từ tài khoản thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 95. E2E-PUSH-0095 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0095 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF [E2E-PUSH-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF (Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Gọi tất cả 6 endpoint admin notifications bằng JWT MEMBER/CHEF |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Phân quyền chặt toàn bộ nhóm `/api/notifications/admin/*` (`push-status`, `broadcast`, `schedules`): chặn `401/403` với Guest, MEMBER và CHEF': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: 100% nhận `403 Forbidden`; không thể phát thông báo giả mạo từ tài khoản thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 96. E2E-PUSH-0096 — Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0096 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM': Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active).<br>2. Thực hiện kịch bản: Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` (Thông báo vừa tạo cách đây 5 giây trên server UTC) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chromium Desktop · Đầy đủ WebSocket SignalR + Web Push FCM' (Chromium 1280x800; Notification.permission=granted + SignalR active); Thông báo vừa tạo cách đây 5 giây trên server UTC |
| 8 | **Kết quả mong đợi** | Trên Chromium Desktop bật đầy đủ WebSocket & Web Push: UI hiển thị đúng `'Just now'` (không bị lệch thành `'7h ago'` khi chuỗi ISO thiếu hậu tố `'Z'`). Cả hộp thư REST, SignalR realtime và FCM sink đều đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 97. E2E-PUSH-0097 — Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0097 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)': Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode).<br>2. Thực hiện kịch bản: Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` (Thông báo vừa tạo cách đây 5 giây trên server UTC) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Firefox Desktop · Quyền Thông báo Trình duyệt Bị Từ chối (Permission Denied)' (Firefox 1280x800; Notification.permission=denied -> SignalR/REST mode); Thông báo vừa tạo cách đây 5 giây trên server UTC |
| 8 | **Kết quả mong đợi** | Trên Firefox khi người dùng từ chối quyền Notification trình duyệt: ứng dụng không văng lỗi Web Push, tự duy trì kênh SignalR + hộp thư REST in-app và đảm bảo: UI hiển thị đúng `'Just now'` (không bị lệch thành `'7h ago'` khi chuỗi ISO thiếu hậu tố `'Z'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 98. E2E-PUSH-0098 — Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0098 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager': Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback).<br>2. Thực hiện kịch bản: Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` (Thông báo vừa tạo cách đây 5 giây trên server UTC) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Safari/WebKit Mobile 360px · Môi trường Không Hỗ trợ PushManager' (WebKit 360x800; PushManager undefined -> graceful fallback); Thông báo vừa tạo cách đây 5 giây trên server UTC |
| 8 | **Kết quả mong đợi** | Trên WebKit Mobile 360x800 thiếu PushManager: UI NotificationDropdown hiển thị gọn trong màn hình hẹp, ẩn nút xin quyền push thừa và vẫn hoàn tất đúng: UI hiển thị đúng `'Just now'` (không bị lệch thành `'7h ago'` khi chuỗi ISO thiếu hậu tố `'Z'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 99. E2E-PUSH-0099 — Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0099 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)': Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID).<br>2. Thực hiện kịch bản: Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` (Thông báo vừa tạo cách đây 5 giây trên server UTC) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Thiết bị Đồng thời (Web SPA + Android Mobile Client cùng Tài khoản)' (Dual active sessions: platform=WEB + platform=ANDROID); Thông báo vừa tạo cách đây 5 giây trên server UTC |
| 8 | **Kết quả mong đợi** | Khi tài khoản đăng nhập đồng thời trên Web SPA và Android Client trong kịch bản 'Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`': trạng thái token/đã đọc đồng bộ nhất quán giữa các thiết bị, bảo đảm: UI hiển thị đúng `'Just now'` (không bị lệch thành `'7h ago'` khi chuỗi ISO thiếu hậu tố `'Z'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |

### 100. E2E-PUSH-0100 — Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-PUSH-0100 |
| 3 | **Tên kiểm thử** | Hành trình Push & Realtime [Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng] — Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` [E2E-PUSH-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E thông báo đẩy, lịch gửi và SignalR ở nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng': Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile).<br>2. Thực hiện kịch bản: Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00` (Thông báo vừa tạo cách đây 5 giây trên server UTC) qua `NotificationDropdown`, `/admin?tab=notifications` và Gateway :8000.<br>3. Kiểm tra NotificationDb, SignalR frames, mock FCM sink và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mạng Chập chờn · Đứt/Nối lại WebSocket & Khử trùng Lũy đẳng' (Intermittent WebSocket drop 5s -> auto-reconnect + REST summary reconcile); Thông báo vừa tạo cách đây 5 giây trên server UTC |
| 8 | **Kết quả mong đợi** | Khi mạng chập chờn gây reconnect WebSocket trong lúc chạy 'Hiển thị thời gian UTC chuẩn xác (`parseUtcDate`) từ SQL Server `.NET DateTime` qua JSON lên `NotificationDropdown` không lệch múi giờ `+07:00`': seenIdsRef và eventKey chặn đứng mọi tin lặp, hòa giải chính xác: UI hiển thị đúng `'Just now'` (không bị lệch thành `'7h ago'` khi chuỗi ISO thiếu hậu tố `'Z'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: NotificationDropdown & firebaseMessaging.js & AdminNotificationsTab -> Gateway (/api/notifications, /hub/notifications) -> notification-service:5007 (FirebasePushDispatcher, NotificationsHub, RecurringNotificationWorker, SubscriptionReminderWorker). |
