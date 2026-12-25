# UI-REALTIME — Thông báo realtime (`NotificationDropdown`), SignalR, Firebase Web Push & Media Upload 3 bước

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `NotificationDropdown`, `realtimeClient.js` (`/hub/notifications`, `/hub/contests`), `firebaseMessaging.js`, `mediaUpload.js` (Cloudinary 3-step)
- **Mã nguồn đối chiếu:** `frontend/src/components/common/navbar/NotificationDropdown.jsx`, `frontend/src/services/realtimeClient.js`, `frontend/src/services/firebaseMessaging.js`, `frontend/src/services/mediaUpload.js`
- **Fixture chuẩn:** Khử trùng `seenIdsRef`, `parseUtcDate` UTC, không auto-prompt push khi `askPermission=false`, giới hạn upload `100 MB` + timeout `5 phút` + `credentials: 'omit'`.
- **Tổng số test case:** **180** (`Critical`: 104 · `Major`: 68 · `Minor`: 8)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-REALTIME-0001` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0001] | Critical | Untested |
| 2 | `UI-REALTIME-0002` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0002] | Critical | Untested |
| 3 | `UI-REALTIME-0003` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0003] | Critical | Untested |
| 4 | `UI-REALTIME-0004` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0004] | Critical | Untested |
| 5 | `UI-REALTIME-0005` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0005] | Critical | Untested |
| 6 | `UI-REALTIME-0006` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0006] | Critical | Untested |
| 7 | `UI-REALTIME-0007` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0007] | Critical | Untested |
| 8 | `UI-REALTIME-0008` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0008] | Critical | Untested |
| 9 | `UI-REALTIME-0009` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0009] | Critical | Untested |
| 10 | `UI-REALTIME-0010` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0010] | Critical | Untested |
| 11 | `UI-REALTIME-0011` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0011] | Critical | Untested |
| 12 | `UI-REALTIME-0012` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0012] | Critical | Untested |
| 13 | `UI-REALTIME-0013` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0013] | Critical | Untested |
| 14 | `UI-REALTIME-0014` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0014] | Critical | Untested |
| 15 | `UI-REALTIME-0015` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0015] | Critical | Untested |
| 16 | `UI-REALTIME-0016` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0016] | Critical | Untested |
| 17 | `UI-REALTIME-0017` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0017] | Major | Untested |
| 18 | `UI-REALTIME-0018` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0018] | Major | Untested |
| 19 | `UI-REALTIME-0019` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0019] | Major | Untested |
| 20 | `UI-REALTIME-0020` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0020] | Major | Untested |
| 21 | `UI-REALTIME-0021` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0021] | Critical | Untested |
| 22 | `UI-REALTIME-0022` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0022] | Critical | Untested |
| 23 | `UI-REALTIME-0023` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0023] | Critical | Untested |
| 24 | `UI-REALTIME-0024` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0024] | Critical | Untested |
| 25 | `UI-REALTIME-0025` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0025] | Critical | Untested |
| 26 | `UI-REALTIME-0026` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0026] | Critical | Untested |
| 27 | `UI-REALTIME-0027` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0027] | Critical | Untested |
| 28 | `UI-REALTIME-0028` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0028] | Critical | Untested |
| 29 | `UI-REALTIME-0029` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0029] | Critical | Untested |
| 30 | `UI-REALTIME-0030` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0030] | Critical | Untested |
| 31 | `UI-REALTIME-0031` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0031] | Critical | Untested |
| 32 | `UI-REALTIME-0032` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0032] | Critical | Untested |
| 33 | `UI-REALTIME-0033` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0033] | Minor | Untested |
| 34 | `UI-REALTIME-0034` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0034] | Minor | Untested |
| 35 | `UI-REALTIME-0035` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0035] | Minor | Untested |
| 36 | `UI-REALTIME-0036` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0036] | Minor | Untested |
| 37 | `UI-REALTIME-0037` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0037] | Major | Untested |
| 38 | `UI-REALTIME-0038` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0038] | Major | Untested |
| 39 | `UI-REALTIME-0039` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0039] | Major | Untested |
| 40 | `UI-REALTIME-0040` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0040] | Major | Untested |
| 41 | `UI-REALTIME-0041` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0041] | Critical | Untested |
| 42 | `UI-REALTIME-0042` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0042] | Critical | Untested |
| 43 | `UI-REALTIME-0043` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0043] | Critical | Untested |
| 44 | `UI-REALTIME-0044` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0044] | Critical | Untested |
| 45 | `UI-REALTIME-0045` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0045] | Minor | Untested |
| 46 | `UI-REALTIME-0046` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0046] | Minor | Untested |
| 47 | `UI-REALTIME-0047` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0047] | Minor | Untested |
| 48 | `UI-REALTIME-0048` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0048] | Minor | Untested |
| 49 | `UI-REALTIME-0049` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0049] | Major | Untested |
| 50 | `UI-REALTIME-0050` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0050] | Major | Untested |
| 51 | `UI-REALTIME-0051` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0051] | Major | Untested |
| 52 | `UI-REALTIME-0052` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0052] | Major | Untested |
| 53 | `UI-REALTIME-0053` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0053] | Critical | Untested |
| 54 | `UI-REALTIME-0054` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0054] | Critical | Untested |
| 55 | `UI-REALTIME-0055` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0055] | Critical | Untested |
| 56 | `UI-REALTIME-0056` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0056] | Critical | Untested |
| 57 | `UI-REALTIME-0057` | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0057] | Major | Untested |
| 58 | `UI-REALTIME-0058` | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0058] | Major | Untested |
| 59 | `UI-REALTIME-0059` | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0059] | Major | Untested |
| 60 | `UI-REALTIME-0060` | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0060] | Major | Untested |
| 61 | `UI-REALTIME-0061` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0061] | Major | Untested |
| 62 | `UI-REALTIME-0062` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0062] | Major | Untested |
| 63 | `UI-REALTIME-0063` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0063] | Major | Untested |
| 64 | `UI-REALTIME-0064` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0064] | Major | Untested |
| 65 | `UI-REALTIME-0065` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0065] | Critical | Untested |
| 66 | `UI-REALTIME-0066` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0066] | Critical | Untested |
| 67 | `UI-REALTIME-0067` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0067] | Critical | Untested |
| 68 | `UI-REALTIME-0068` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0068] | Critical | Untested |
| 69 | `UI-REALTIME-0069` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0069] | Major | Untested |
| 70 | `UI-REALTIME-0070` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0070] | Major | Untested |
| 71 | `UI-REALTIME-0071` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0071] | Major | Untested |
| 72 | `UI-REALTIME-0072` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0072] | Major | Untested |
| 73 | `UI-REALTIME-0073` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0073] | Major | Untested |
| 74 | `UI-REALTIME-0074` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0074] | Major | Untested |
| 75 | `UI-REALTIME-0075` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0075] | Major | Untested |
| 76 | `UI-REALTIME-0076` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0076] | Major | Untested |
| 77 | `UI-REALTIME-0077` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0077] | Critical | Untested |
| 78 | `UI-REALTIME-0078` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0078] | Critical | Untested |
| 79 | `UI-REALTIME-0079` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0079] | Critical | Untested |
| 80 | `UI-REALTIME-0080` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0080] | Critical | Untested |
| 81 | `UI-REALTIME-0081` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0081] | Critical | Untested |
| 82 | `UI-REALTIME-0082` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0082] | Critical | Untested |
| 83 | `UI-REALTIME-0083` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0083] | Critical | Untested |
| 84 | `UI-REALTIME-0084` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0084] | Critical | Untested |
| 85 | `UI-REALTIME-0085` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0085] | Major | Untested |
| 86 | `UI-REALTIME-0086` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0086] | Major | Untested |
| 87 | `UI-REALTIME-0087` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0087] | Major | Untested |
| 88 | `UI-REALTIME-0088` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0088] | Major | Untested |
| 89 | `UI-REALTIME-0089` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0089] | Major | Untested |
| 90 | `UI-REALTIME-0090` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0090] | Major | Untested |
| 91 | `UI-REALTIME-0091` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0091] | Major | Untested |
| 92 | `UI-REALTIME-0092` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0092] | Major | Untested |
| 93 | `UI-REALTIME-0093` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0093] | Critical | Untested |
| 94 | `UI-REALTIME-0094` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0094] | Critical | Untested |
| 95 | `UI-REALTIME-0095` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0095] | Critical | Untested |
| 96 | `UI-REALTIME-0096` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0096] | Critical | Untested |
| 97 | `UI-REALTIME-0097` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0097] | Critical | Untested |
| 98 | `UI-REALTIME-0098` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0098] | Critical | Untested |
| 99 | `UI-REALTIME-0099` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0099] | Critical | Untested |
| 100 | `UI-REALTIME-0100` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0100] | Critical | Untested |
| 101 | `UI-REALTIME-0101` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0101] | Critical | Untested |
| 102 | `UI-REALTIME-0102` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0102] | Critical | Untested |
| 103 | `UI-REALTIME-0103` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0103] | Critical | Untested |
| 104 | `UI-REALTIME-0104` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0104] | Critical | Untested |
| 105 | `UI-REALTIME-0105` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0105] | Major | Untested |
| 106 | `UI-REALTIME-0106` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0106] | Major | Untested |
| 107 | `UI-REALTIME-0107` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0107] | Major | Untested |
| 108 | `UI-REALTIME-0108` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0108] | Major | Untested |
| 109 | `UI-REALTIME-0109` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0109] | Major | Untested |
| 110 | `UI-REALTIME-0110` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0110] | Major | Untested |
| 111 | `UI-REALTIME-0111` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0111] | Major | Untested |
| 112 | `UI-REALTIME-0112` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0112] | Major | Untested |
| 113 | `UI-REALTIME-0113` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0113] | Major | Untested |
| 114 | `UI-REALTIME-0114` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0114] | Major | Untested |
| 115 | `UI-REALTIME-0115` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0115] | Major | Untested |
| 116 | `UI-REALTIME-0116` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0116] | Major | Untested |
| 117 | `UI-REALTIME-0117` | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0117] | Critical | Untested |
| 118 | `UI-REALTIME-0118` | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0118] | Critical | Untested |
| 119 | `UI-REALTIME-0119` | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0119] | Critical | Untested |
| 120 | `UI-REALTIME-0120` | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0120] | Critical | Untested |
| 121 | `UI-REALTIME-0121` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0121] | Critical | Untested |
| 122 | `UI-REALTIME-0122` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0122] | Critical | Untested |
| 123 | `UI-REALTIME-0123` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0123] | Critical | Untested |
| 124 | `UI-REALTIME-0124` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0124] | Critical | Untested |
| 125 | `UI-REALTIME-0125` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0125] | Major | Untested |
| 126 | `UI-REALTIME-0126` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0126] | Major | Untested |
| 127 | `UI-REALTIME-0127` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0127] | Major | Untested |
| 128 | `UI-REALTIME-0128` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0128] | Major | Untested |
| 129 | `UI-REALTIME-0129` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0129] | Critical | Untested |
| 130 | `UI-REALTIME-0130` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0130] | Critical | Untested |
| 131 | `UI-REALTIME-0131` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0131] | Critical | Untested |
| 132 | `UI-REALTIME-0132` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0132] | Critical | Untested |
| 133 | `UI-REALTIME-0133` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0133] | Critical | Untested |
| 134 | `UI-REALTIME-0134` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0134] | Critical | Untested |
| 135 | `UI-REALTIME-0135` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0135] | Critical | Untested |
| 136 | `UI-REALTIME-0136` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0136] | Critical | Untested |
| 137 | `UI-REALTIME-0137` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0137] | Major | Untested |
| 138 | `UI-REALTIME-0138` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0138] | Major | Untested |
| 139 | `UI-REALTIME-0139` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0139] | Major | Untested |
| 140 | `UI-REALTIME-0140` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0140] | Major | Untested |
| 141 | `UI-REALTIME-0141` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0141] | Major | Untested |
| 142 | `UI-REALTIME-0142` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0142] | Major | Untested |
| 143 | `UI-REALTIME-0143` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0143] | Major | Untested |
| 144 | `UI-REALTIME-0144` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0144] | Major | Untested |
| 145 | `UI-REALTIME-0145` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0145] | Major | Untested |
| 146 | `UI-REALTIME-0146` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0146] | Major | Untested |
| 147 | `UI-REALTIME-0147` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0147] | Major | Untested |
| 148 | `UI-REALTIME-0148` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0148] | Major | Untested |
| 149 | `UI-REALTIME-0149` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0149] | Critical | Untested |
| 150 | `UI-REALTIME-0150` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0150] | Critical | Untested |
| 151 | `UI-REALTIME-0151` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0151] | Critical | Untested |
| 152 | `UI-REALTIME-0152` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0152] | Critical | Untested |
| 153 | `UI-REALTIME-0153` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0153] | Critical | Untested |
| 154 | `UI-REALTIME-0154` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0154] | Critical | Untested |
| 155 | `UI-REALTIME-0155` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0155] | Critical | Untested |
| 156 | `UI-REALTIME-0156` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0156] | Critical | Untested |
| 157 | `UI-REALTIME-0157` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0157] | Critical | Untested |
| 158 | `UI-REALTIME-0158` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0158] | Critical | Untested |
| 159 | `UI-REALTIME-0159` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0159] | Critical | Untested |
| 160 | `UI-REALTIME-0160` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0160] | Critical | Untested |
| 161 | `UI-REALTIME-0161` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0161] | Critical | Untested |
| 162 | `UI-REALTIME-0162` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0162] | Critical | Untested |
| 163 | `UI-REALTIME-0163` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0163] | Critical | Untested |
| 164 | `UI-REALTIME-0164` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0164] | Critical | Untested |
| 165 | `UI-REALTIME-0165` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0165] | Critical | Untested |
| 166 | `UI-REALTIME-0166` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0166] | Critical | Untested |
| 167 | `UI-REALTIME-0167` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0167] | Critical | Untested |
| 168 | `UI-REALTIME-0168` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0168] | Critical | Untested |
| 169 | `UI-REALTIME-0169` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0169] | Critical | Untested |
| 170 | `UI-REALTIME-0170` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0170] | Critical | Untested |
| 171 | `UI-REALTIME-0171` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0171] | Critical | Untested |
| 172 | `UI-REALTIME-0172` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0172] | Critical | Untested |
| 173 | `UI-REALTIME-0173` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0173] | Critical | Untested |
| 174 | `UI-REALTIME-0174` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0174] | Critical | Untested |
| 175 | `UI-REALTIME-0175` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0175] | Critical | Untested |
| 176 | `UI-REALTIME-0176` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0176] | Critical | Untested |
| 177 | `UI-REALTIME-0177` | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0177] | Major | Untested |
| 178 | `UI-REALTIME-0178` | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0178] | Major | Untested |
| 179 | `UI-REALTIME-0179` | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0179] | Major | Untested |
| 180 | `UI-REALTIME-0180` | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-REALTIME-0001 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0001 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge (3 thông báo (2 unread, 1 read)).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='summary_load'; 3 thông báo (2 unread, 1 read) |
| 8 | **Kết quả mong đợi** | Chuông Navbar hiện badge số 2; mở dropdown hiển thị đủ 3 thông báo theo thứ tự mới nhất. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 2. UI-REALTIME-0002 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0002 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge (3 thông báo (2 unread, 1 read)).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='summary_load'; 3 thông báo (2 unread, 1 read) |
| 8 | **Kết quả mong đợi** | Chuông Navbar hiện badge số 2; mở dropdown hiển thị đủ 3 thông báo theo thứ tự mới nhất. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 3. UI-REALTIME-0003 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0003 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge (3 thông báo (2 unread, 1 read)).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='summary_load'; 3 thông báo (2 unread, 1 read) |
| 8 | **Kết quả mong đợi** | Chuông Navbar hiện badge số 2; mở dropdown hiển thị đủ 3 thông báo theo thứ tự mới nhất. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 4. UI-REALTIME-0004 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0004 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge [UI-REALTIME-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Tải hộp thư thông báo (GET /api/notifications/summary) khi đăng nhập hiển thị đúng unreadCount badge (3 thông báo (2 unread, 1 read)).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='summary_load'; 3 thông báo (2 unread, 1 read) |
| 8 | **Kết quả mong đợi** | Chuông Navbar hiện badge số 2; mở dropdown hiển thị đủ 3 thông báo theo thứ tự mới nhất. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 5. UI-REALTIME-0005 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0005 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications (isAuthenticated=false).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='guest_isolated'; isAuthenticated=false |
| 8 | **Kết quả mong đợi** | Không hiển thị chuông thông báo, không gọi GET /notifications/* và không giữ kết nối WebSocket /hub/notifications. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 6. UI-REALTIME-0006 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0006 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications (isAuthenticated=false).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='guest_isolated'; isAuthenticated=false |
| 8 | **Kết quả mong đợi** | Không hiển thị chuông thông báo, không gọi GET /notifications/* và không giữ kết nối WebSocket /hub/notifications. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 7. UI-REALTIME-0007 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0007 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications (isAuthenticated=false).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='guest_isolated'; isAuthenticated=false |
| 8 | **Kết quả mong đợi** | Không hiển thị chuông thông báo, không gọi GET /notifications/* và không giữ kết nối WebSocket /hub/notifications. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 8. UI-REALTIME-0008 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0008 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications [UI-REALTIME-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Khi ở trạng thái chưa đăng nhập (hoặc vừa đăng xuất): ẩn NotificationDropdown và ngắt /hub/notifications (isAuthenticated=false).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='guest_isolated'; isAuthenticated=false |
| 8 | **Kết quả mong đợi** | Không hiển thị chuông thông báo, không gọi GET /notifications/* và không giữ kết nối WebSocket /hub/notifications. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 9. UI-REALTIME-0009 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0009 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 (Click thông báo unread id=901).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='mark_one_read'; Click thông báo unread id=901 |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/901/read; unreadCount giảm 2 -> 1 và điều hướng nội bộ an toàn qua getSafeInternalPath. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 10. UI-REALTIME-0010 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0010 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 (Click thông báo unread id=901).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='mark_one_read'; Click thông báo unread id=901 |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/901/read; unreadCount giảm 2 -> 1 và điều hướng nội bộ an toàn qua getSafeInternalPath. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 11. UI-REALTIME-0011 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0011 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 (Click thông báo unread id=901).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='mark_one_read'; Click thông báo unread id=901 |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/901/read; unreadCount giảm 2 -> 1 và điều hướng nội bộ an toàn qua getSafeInternalPath. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 12. UI-REALTIME-0012 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0012 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 [UI-REALTIME-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Đánh dấu đã đọc 1 thông báo (PUT /api/notifications/:id/read) giảm unreadCount đi 1 (Click thông báo unread id=901).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='mark_one_read'; Click thông báo unread id=901 |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/901/read; unreadCount giảm 2 -> 1 và điều hướng nội bộ an toàn qua getSafeInternalPath. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 13. UI-REALTIME-0013 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0013 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 (Click 'Mark all as read').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='mark_all_read'; Click 'Mark all as read' |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/read-all; badge số biến mất và toàn bộ mục chuyển sang trạng thái đã đọc. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 14. UI-REALTIME-0014 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0014 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 (Click 'Mark all as read').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='mark_all_read'; Click 'Mark all as read' |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/read-all; badge số biến mất và toàn bộ mục chuyển sang trạng thái đã đọc. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 15. UI-REALTIME-0015 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0015 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 (Click 'Mark all as read').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='mark_all_read'; Click 'Mark all as read' |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/read-all; badge số biến mất và toàn bộ mục chuyển sang trạng thái đã đọc. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 16. UI-REALTIME-0016 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0016 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 [UI-REALTIME-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Đánh dấu tất cả đã đọc (PUT /api/notifications/read-all) đưa unreadCount về 0 (Click 'Mark all as read').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='mark_all_read'; Click 'Mark all as read' |
| 8 | **Kết quả mong đợi** | Gọi PUT /api/notifications/read-all; badge số biến mất và toàn bộ mục chuyển sang trạng thái đã đọc. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 17. UI-REALTIME-0017 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0017 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) (notifFilter: 'all' <-> 'unread').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='filter_unread'; notifFilter: 'all' <-> 'unread' |
| 8 | **Kết quả mong đợi** | Tab Unread chỉ lọc thông báo isRead=false; khi hết tin chưa đọc hiển thị thông điệp đã đọc hết gọn gàng. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 18. UI-REALTIME-0018 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0018 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) (notifFilter: 'all' <-> 'unread').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='filter_unread'; notifFilter: 'all' <-> 'unread' |
| 8 | **Kết quả mong đợi** | Tab Unread chỉ lọc thông báo isRead=false; khi hết tin chưa đọc hiển thị thông điệp đã đọc hết gọn gàng. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 19. UI-REALTIME-0019 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0019 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) (notifFilter: 'all' <-> 'unread').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='filter_unread'; notifFilter: 'all' <-> 'unread' |
| 8 | **Kết quả mong đợi** | Tab Unread chỉ lọc thông báo isRead=false; khi hết tin chưa đọc hiển thị thông điệp đã đọc hết gọn gàng. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 20. UI-REALTIME-0020 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0020 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) [UI-REALTIME-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Chuyển bộ lọc danh sách trong dropdown giữa All và Unread (notifFilter) (notifFilter: 'all' <-> 'unread').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='filter_unread'; notifFilter: 'all' <-> 'unread' |
| 8 | **Kết quả mong đợi** | Tab Unread chỉ lọc thông báo isRead=false; khi hết tin chưa đọc hiển thị thông điệp đã đọc hết gọn gàng. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 21. UI-REALTIME-0021 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0021 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) (Sự kiện mới {notificationId:905, title:'New Recipe'}).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='live_push_event'; Sự kiện mới {notificationId:905, title:'New Recipe'} |
| 8 | **Kết quả mong đợi** | Chèn thông báo 905 lên đầu danh sách, tăng unreadCount thêm +1 (và hiện liveToast 8000ms khi kênh push trực tiếp đang mở). Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 22. UI-REALTIME-0022 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0022 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) (Sự kiện mới {notificationId:905, title:'New Recipe'}).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='live_push_event'; Sự kiện mới {notificationId:905, title:'New Recipe'} |
| 8 | **Kết quả mong đợi** | Chèn thông báo 905 lên đầu danh sách, tăng unreadCount thêm +1 (và hiện liveToast 8000ms khi kênh push trực tiếp đang mở). Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 23. UI-REALTIME-0023 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0023 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) (Sự kiện mới {notificationId:905, title:'New Recipe'}).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='live_push_event'; Sự kiện mới {notificationId:905, title:'New Recipe'} |
| 8 | **Kết quả mong đợi** | Chèn thông báo 905 lên đầu danh sách, tăng unreadCount thêm +1 (và hiện liveToast 8000ms khi kênh push trực tiếp đang mở). Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 24. UI-REALTIME-0024 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0024 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) [UI-REALTIME-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Xử lý thông báo mới phát sinh (qua sự kiện notificationReceived / ReceiveNotification hoặc đồng bộ hộp thư) (Sự kiện mới {notificationId:905, title:'New Recipe'}).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='live_push_event'; Sự kiện mới {notificationId:905, title:'New Recipe'} |
| 8 | **Kết quả mong đợi** | Chèn thông báo 905 lên đầu danh sách, tăng unreadCount thêm +1 (và hiện liveToast 8000ms khi kênh push trực tiếp đang mở). Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 25. UI-REALTIME-0025 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0025 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) (Nhận notificationId=905 lặp 2 lần liên tiếp).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='dedup_seen_ids'; Nhận notificationId=905 lặp 2 lần liên tiếp |
| 8 | **Kết quả mong đợi** | NotificationDropdown L150 chặn trùng qua seenIdsRef.current.has(905); danh sách và unreadCount KHÔNG bị cộng đôi. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 26. UI-REALTIME-0026 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0026 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) (Nhận notificationId=905 lặp 2 lần liên tiếp).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='dedup_seen_ids'; Nhận notificationId=905 lặp 2 lần liên tiếp |
| 8 | **Kết quả mong đợi** | NotificationDropdown L150 chặn trùng qua seenIdsRef.current.has(905); danh sách và unreadCount KHÔNG bị cộng đôi. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 27. UI-REALTIME-0027 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0027 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) (Nhận notificationId=905 lặp 2 lần liên tiếp).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='dedup_seen_ids'; Nhận notificationId=905 lặp 2 lần liên tiếp |
| 8 | **Kết quả mong đợi** | NotificationDropdown L150 chặn trùng qua seenIdsRef.current.has(905); danh sách và unreadCount KHÔNG bị cộng đôi. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 28. UI-REALTIME-0028 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0028 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) [UI-REALTIME-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Khử trùng lặp bằng seenIdsRef khi cùng notificationId=905 đến từ nhiều nguồn (SignalR + FCM + REST) (Nhận notificationId=905 lặp 2 lần liên tiếp).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='dedup_seen_ids'; Nhận notificationId=905 lặp 2 lần liên tiếp |
| 8 | **Kết quả mong đợi** | NotificationDropdown L150 chặn trùng qua seenIdsRef.current.has(905); danh sách và unreadCount KHÔNG bị cộng đôi. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 29. UI-REALTIME-0029 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0029 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) (Mất mạng/socket -> khôi phục -> GET /notifications/summary).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='reconnect_reconcile'; Mất mạng/socket -> khôi phục -> GET /notifications/summary |
| 8 | **Kết quả mong đợi** | Đồng bộ lại danh sách và unreadCount chuẩn xác với máy chủ mà không nhân đôi các bản ghi đã có. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 30. UI-REALTIME-0030 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0030 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) (Mất mạng/socket -> khôi phục -> GET /notifications/summary).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='reconnect_reconcile'; Mất mạng/socket -> khôi phục -> GET /notifications/summary |
| 8 | **Kết quả mong đợi** | Đồng bộ lại danh sách và unreadCount chuẩn xác với máy chủ mà không nhân đôi các bản ghi đã có. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 31. UI-REALTIME-0031 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0031 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) (Mất mạng/socket -> khôi phục -> GET /notifications/summary).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='reconnect_reconcile'; Mất mạng/socket -> khôi phục -> GET /notifications/summary |
| 8 | **Kết quả mong đợi** | Đồng bộ lại danh sách và unreadCount chuẩn xác với máy chủ mà không nhân đôi các bản ghi đã có. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 32. UI-REALTIME-0032 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0032 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) [UI-REALTIME-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Hòa giải trạng thái hộp thư sau khi mất kết nối rồi khôi phục (gọi lại REST summary) (Mất mạng/socket -> khôi phục -> GET /notifications/summary).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='reconnect_reconcile'; Mất mạng/socket -> khôi phục -> GET /notifications/summary |
| 8 | **Kết quả mong đợi** | Đồng bộ lại danh sách và unreadCount chuẩn xác với máy chủ mà không nhân đôi các bản ghi đã có. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 33. UI-REALTIME-0033 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0033 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) (4 thông báo thuộc 4 nhóm chủ đề).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='meta_categorize'; 4 thông báo thuộc 4 nhóm chủ đề |
| 8 | **Kết quả mong đợi** | Mỗi thông báo hiển thị đúng nhãn tag, biểu tượng iconClass và chữ CTA tương ứng. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 34. UI-REALTIME-0034 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0034 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) (4 thông báo thuộc 4 nhóm chủ đề).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='meta_categorize'; 4 thông báo thuộc 4 nhóm chủ đề |
| 8 | **Kết quả mong đợi** | Mỗi thông báo hiển thị đúng nhãn tag, biểu tượng iconClass và chữ CTA tương ứng. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 35. UI-REALTIME-0035 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0035 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) (4 thông báo thuộc 4 nhóm chủ đề).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='meta_categorize'; 4 thông báo thuộc 4 nhóm chủ đề |
| 8 | **Kết quả mong đợi** | Mỗi thông báo hiển thị đúng nhãn tag, biểu tượng iconClass và chữ CTA tương ứng. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 36. UI-REALTIME-0036 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0036 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) [UI-REALTIME-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Phân loại nhãn thông báo thông minh (getNotificationMeta: CHEF'S SELECTION, VIP PRIVILEGE, CONTEST & AWARDS, CONCIERGE ALERT) (4 thông báo thuộc 4 nhóm chủ đề).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='meta_categorize'; 4 thông báo thuộc 4 nhóm chủ đề |
| 8 | **Kết quả mong đợi** | Mỗi thông báo hiển thị đúng nhãn tag, biểu tượng iconClass và chữ CTA tương ứng. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 37. UI-REALTIME-0037 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0037 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') (createdAt ISO UTC không hậu tố 'Z').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='utc_relative_time'; createdAt ISO UTC không hậu tố 'Z' |
| 8 | **Kết quả mong đợi** | parseUtcDate chuẩn hóa đúng múi giờ UTC nên hiển thị 'Just now', '15m ago', '2h ago' chính xác, không lệch 7 giờ. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 38. UI-REALTIME-0038 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0038 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') (createdAt ISO UTC không hậu tố 'Z').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='utc_relative_time'; createdAt ISO UTC không hậu tố 'Z' |
| 8 | **Kết quả mong đợi** | parseUtcDate chuẩn hóa đúng múi giờ UTC nên hiển thị 'Just now', '15m ago', '2h ago' chính xác, không lệch 7 giờ. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 39. UI-REALTIME-0039 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0039 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') (createdAt ISO UTC không hậu tố 'Z').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='utc_relative_time'; createdAt ISO UTC không hậu tố 'Z' |
| 8 | **Kết quả mong đợi** | parseUtcDate chuẩn hóa đúng múi giờ UTC nên hiển thị 'Just now', '15m ago', '2h ago' chính xác, không lệch 7 giờ. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 40. UI-REALTIME-0040 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0040 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') [UI-REALTIME-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Định dạng thời gian tương đối chuẩn UTC (formatNotificationTime + parseUtcDate nối 'Z') (createdAt ISO UTC không hậu tố 'Z').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='utc_relative_time'; createdAt ISO UTC không hậu tố 'Z' |
| 8 | **Kết quả mong đợi** | parseUtcDate chuẩn hóa đúng múi giờ UTC nên hiển thị 'Just now', '15m ago', '2h ago' chính xác, không lệch 7 giờ. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 41. UI-REALTIME-0041 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0041 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' (actionUrl='//evil.com/phish' vs '/recipes/501').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='safe_action_url'; actionUrl='//evil.com/phish' vs '/recipes/501' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath trả null với '//evil.com/phish' (không chuyển trang độc hại) và chỉ cho phép path nội bộ hợp lệ. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 42. UI-REALTIME-0042 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0042 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' (actionUrl='//evil.com/phish' vs '/recipes/501').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='safe_action_url'; actionUrl='//evil.com/phish' vs '/recipes/501' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath trả null với '//evil.com/phish' (không chuyển trang độc hại) và chỉ cho phép path nội bộ hợp lệ. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 43. UI-REALTIME-0043 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0043 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' (actionUrl='//evil.com/phish' vs '/recipes/501').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='safe_action_url'; actionUrl='//evil.com/phish' vs '/recipes/501' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath trả null với '//evil.com/phish' (không chuyển trang độc hại) và chỉ cho phép path nội bộ hợp lệ. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 44. UI-REALTIME-0044 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0044 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' [UI-REALTIME-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Bảo mật điều hướng thông báo qua getSafeInternalPath: chặn '//evil.com' và 'javascript:' (actionUrl='//evil.com/phish' vs '/recipes/501').<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='safe_action_url'; actionUrl='//evil.com/phish' vs '/recipes/501' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath trả null với '//evil.com/phish' (không chuyển trang độc hại) và chỉ cho phép path nội bộ hợp lệ. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 45. UI-REALTIME-0045 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0045 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape (Dropdown đang mở -> click ngoài / nhấn Escape).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='close_outside_esc'; Dropdown đang mở -> click ngoài / nhấn Escape |
| 8 | **Kết quả mong đợi** | showNotifDropdown chuyển về false gọn gàng, không cản trở thao tác khác trên Navbar. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 46. UI-REALTIME-0046 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0046 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape (Dropdown đang mở -> click ngoài / nhấn Escape).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='close_outside_esc'; Dropdown đang mở -> click ngoài / nhấn Escape |
| 8 | **Kết quả mong đợi** | showNotifDropdown chuyển về false gọn gàng, không cản trở thao tác khác trên Navbar. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 47. UI-REALTIME-0047 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0047 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape (Dropdown đang mở -> click ngoài / nhấn Escape).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='close_outside_esc'; Dropdown đang mở -> click ngoài / nhấn Escape |
| 8 | **Kết quả mong đợi** | showNotifDropdown chuyển về false gọn gàng, không cản trở thao tác khác trên Navbar. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 48. UI-REALTIME-0048 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0048 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape [UI-REALTIME-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Đóng NotificationDropdown khi click ra ngoài vùng notifRef hoặc nhấn phím Escape (Dropdown đang mở -> click ngoài / nhấn Escape).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='close_outside_esc'; Dropdown đang mở -> click ngoài / nhấn Escape |
| 8 | **Kết quả mong đợi** | showNotifDropdown chuyển về false gọn gàng, không cản trở thao tác khác trên Navbar. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 49. UI-REALTIME-0049 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0049 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout (Toast đang hiển thị -> nhấn Sign Out).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='cleanup_timers'; Toast đang hiển thị -> nhấn Sign Out |
| 8 | **Kết quả mong đợi** | clearTimeout, connection.stop() và unsubscribeForegroundRef được gọi đầy đủ, không phát sinh lỗi memory leak. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 50. UI-REALTIME-0050 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0050 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout (Toast đang hiển thị -> nhấn Sign Out).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='cleanup_timers'; Toast đang hiển thị -> nhấn Sign Out |
| 8 | **Kết quả mong đợi** | clearTimeout, connection.stop() và unsubscribeForegroundRef được gọi đầy đủ, không phát sinh lỗi memory leak. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 51. UI-REALTIME-0051 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0051 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout (Toast đang hiển thị -> nhấn Sign Out).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='cleanup_timers'; Toast đang hiển thị -> nhấn Sign Out |
| 8 | **Kết quả mong đợi** | clearTimeout, connection.stop() và unsubscribeForegroundRef được gọi đầy đủ, không phát sinh lỗi memory leak. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 52. UI-REALTIME-0052 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0052 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout [UI-REALTIME-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Dọn dẹp toastTimerRef, kết nối SignalR và listener FCM foreground khi unmount hoặc logout (Toast đang hiển thị -> nhấn Sign Out).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='cleanup_timers'; Toast đang hiển thị -> nhấn Sign Out |
| 8 | **Kết quả mong đợi** | clearTimeout, connection.stop() và unsubscribeForegroundRef được gọi đầy đủ, không phát sinh lỗi memory leak. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 53. UI-REALTIME-0053 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0053 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef (User A có 5 tin -> Logout -> Login User B có 1 tin).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='switch_user_isolation'; User A có 5 tin -> Logout -> Login User B có 1 tin |
| 8 | **Kết quả mong đợi** | Hộp thư chỉ hiển thị đúng 1 tin của User B, tuyệt đối không lưu lại thông báo cũ của User A. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 54. UI-REALTIME-0054 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0054 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef (User A có 5 tin -> Logout -> Login User B có 1 tin).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='switch_user_isolation'; User A có 5 tin -> Logout -> Login User B có 1 tin |
| 8 | **Kết quả mong đợi** | Hộp thư chỉ hiển thị đúng 1 tin của User B, tuyệt đối không lưu lại thông báo cũ của User A. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 55. UI-REALTIME-0055 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0055 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef (User A có 5 tin -> Logout -> Login User B có 1 tin).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='switch_user_isolation'; User A có 5 tin -> Logout -> Login User B có 1 tin |
| 8 | **Kết quả mong đợi** | Hộp thư chỉ hiển thị đúng 1 tin của User B, tuyệt đối không lưu lại thông báo cũ của User A. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 56. UI-REALTIME-0056 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0056 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef [UI-REALTIME-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Đổi tài khoản liên tiếp (User A -> Logout -> User B) làm sạch hoàn toàn hộp thư và seenIdsRef (User A có 5 tin -> Logout -> Login User B có 1 tin).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='switch_user_isolation'; User A có 5 tin -> Logout -> Login User B có 1 tin |
| 8 | **Kết quả mong đợi** | Hộp thư chỉ hiển thị đúng 1 tin của User B, tuyệt đối không lưu lại thông báo cũ của User A. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 57. UI-REALTIME-0057 — NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0057 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Desktop 1280px (SignalR Connected)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Desktop 1280px (SignalR Connected)): Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=1280x800; signalr=connected).<br>2. Thực hiện kịch bản: Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại (GET /notifications/summary -> 503).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=1280x800; signalr=connected; scenario='summary_503_resilience'; GET /notifications/summary -> 503 |
| 8 | **Kết quả mong đợi** | Lỗi được xử lý êm, thanh điều hướng và các trang nghiệp vụ vẫn hoạt động bình thường. Trên Desktop 1280px với WebSocket /hub/notifications đang kết nối realtime ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 58. UI-REALTIME-0058 — NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0058 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Admin · Desktop 1280px (Đang mở /admin?tab=notifications)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Admin · Desktop 1280px (Đang mở /admin?tab=notifications)): Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=ADMIN; route=/admin?tab=notifications; signalr=connected).<br>2. Thực hiện kịch bản: Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại (GET /notifications/summary -> 503).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; route=/admin?tab=notifications; signalr=connected; scenario='summary_503_resilience'; GET /notifications/summary -> 503 |
| 8 | **Kết quả mong đợi** | Lỗi được xử lý êm, thanh điều hướng và các trang nghiệp vụ vẫn hoạt động bình thường. Phiên Admin vừa mở tab quản trị thông báo vừa nhận cập nhật trên chuông Navbar mà không xung đột kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 59. UI-REALTIME-0059 — NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0059 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Member · Mobile 360x800 (Header thu gọn)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Member · Mobile 360x800 (Header thu gọn)): Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; viewport=360x800; signalr=connected).<br>2. Thực hiện kịch bản: Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại (GET /notifications/summary -> 503).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; viewport=360x800; signalr=connected; scenario='summary_503_resilience'; GET /notifications/summary -> 503 |
| 8 | **Kết quả mong đợi** | Lỗi được xử lý êm, thanh điều hướng và các trang nghiệp vụ vẫn hoạt động bình thường. Trên màn hình Mobile 360x800, khung dropdown thông báo và liveToast nằm gọn trong chiều rộng màn hình, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 60. UI-REALTIME-0060 — NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0060 |
| 3 | **Tên kiểm thử** | NotificationDropdown [Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)] — Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại [UI-REALTIME-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hộp thư thông báo trong ngữ cảnh (Chế độ suy giảm khi SignalR /hub/notifications lỗi 502 (REST Fallback)): Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Thiết lập môi trường (role=MEMBER; signalr=502_blocked -> REST fallback).<br>2. Thực hiện kịch bản: Lỗi API GET /api/notifications/summary (503) không làm sập thanh Navbar hay trang hiện tại (GET /notifications/summary -> 503).<br>3. Xác minh badge unreadCount, danh sách dropdown, toast và kết nối mạng. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; signalr=502_blocked -> REST fallback; scenario='summary_503_resilience'; GET /notifications/summary -> 503 |
| 8 | **Kết quả mong đợi** | Lỗi được xử lý êm, thanh điều hướng và các trang nghiệp vụ vẫn hoạt động bình thường. Khi WebSocket /hub/notifications bị chặn 502, realtimeClient bắt lỗi êm không làm vỡ UI và hộp thư vẫn vận hành đúng qua REST API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 61. UI-REALTIME-0061 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0061 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) (navigator.userAgent chứa 'jsdom').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; navigator.userAgent chứa 'jsdom' |
| 8 | **Kết quả mong đợi** | Trả ngay hàm cleanup rỗng () => {} để các bài test Vitest chạy nhanh, không mở socket thật. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 62. UI-REALTIME-0062 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0062 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) (navigator.userAgent chứa 'jsdom').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; navigator.userAgent chứa 'jsdom' |
| 8 | **Kết quả mong đợi** | Trả ngay hàm cleanup rỗng () => {} để các bài test Vitest chạy nhanh, không mở socket thật. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 63. UI-REALTIME-0063 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0063 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) (navigator.userAgent chứa 'jsdom').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; navigator.userAgent chứa 'jsdom' |
| 8 | **Kết quả mong đợi** | Trả ngay hàm cleanup rỗng () => {} để các bài test Vitest chạy nhanh, không mở socket thật. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 64. UI-REALTIME-0064 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0064 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) [UI-REALTIME-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: realtimeClient tự bỏ qua kết nối SignalR trong môi trường kiểm thử jsdom (isJsdomRuntime=true) (navigator.userAgent chứa 'jsdom').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; navigator.userAgent chứa 'jsdom' |
| 8 | **Kết quả mong đợi** | Trả ngay hàm cleanup rỗng () => {} để các bài test Vitest chạy nhanh, không mở socket thật. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 65. UI-REALTIME-0065 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0065 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) (token='QA_JWT_VALID').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; token='QA_JWT_VALID' |
| 8 | **Kết quả mong đợi** | HubConnection khởi tạo đúng URL /hub/notifications kèm accessTokenFactory và 4 mốc backoff tự động kết nối lại. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 66. UI-REALTIME-0066 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0066 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) (token='QA_JWT_VALID').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; token='QA_JWT_VALID' |
| 8 | **Kết quả mong đợi** | HubConnection khởi tạo đúng URL /hub/notifications kèm accessTokenFactory và 4 mốc backoff tự động kết nối lại. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 67. UI-REALTIME-0067 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0067 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) (token='QA_JWT_VALID').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; token='QA_JWT_VALID' |
| 8 | **Kết quả mong đợi** | HubConnection khởi tạo đúng URL /hub/notifications kèm accessTokenFactory và 4 mốc backoff tự động kết nối lại. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 68. UI-REALTIME-0068 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0068 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) [UI-REALTIME-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: subscribeToNotifications truyền accessTokenFactory gắn JWT và cấu hình withAutomaticReconnect([0,2000,5000,15000]) (token='QA_JWT_VALID').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; token='QA_JWT_VALID' |
| 8 | **Kết quả mong đợi** | HubConnection khởi tạo đúng URL /hub/notifications kèm accessTokenFactory và 4 mốc backoff tự động kết nối lại. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 69. UI-REALTIME-0069 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0069 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null (token=null \| '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; token=null \| '' |
| 8 | **Kết quả mong đợi** | Trả về hàm cleanup rỗng ngay lập tức, không gọi HubConnection.start(). Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 70. UI-REALTIME-0070 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0070 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null (token=null \| '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; token=null \| '' |
| 8 | **Kết quả mong đợi** | Trả về hàm cleanup rỗng ngay lập tức, không gọi HubConnection.start(). Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 71. UI-REALTIME-0071 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0071 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null (token=null \| '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; token=null \| '' |
| 8 | **Kết quả mong đợi** | Trả về hàm cleanup rỗng ngay lập tức, không gọi HubConnection.start(). Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 72. UI-REALTIME-0072 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0072 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null [UI-REALTIME-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: subscribeToNotifications từ chối mở kết nối ngay khi token rỗng hoặc null (token=null \| '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; token=null \| '' |
| 8 | **Kết quả mong đợi** | Trả về hàm cleanup rỗng ngay lập tức, không gọi HubConnection.start(). Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 73. UI-REALTIME-0073 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0073 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline (HubConnection.start() reject Error).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; HubConnection.start() reject Error |
| 8 | **Kết quả mong đợi** | Khối catch xử lý êm không để unhandled rejection làm sập React tree; ứng dụng tiếp tục dùng REST. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 74. UI-REALTIME-0074 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0074 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline (HubConnection.start() reject Error).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; HubConnection.start() reject Error |
| 8 | **Kết quả mong đợi** | Khối catch xử lý êm không để unhandled rejection làm sập React tree; ứng dụng tiếp tục dùng REST. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 75. UI-REALTIME-0075 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0075 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline (HubConnection.start() reject Error).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; HubConnection.start() reject Error |
| 8 | **Kết quả mong đợi** | Khối catch xử lý êm không để unhandled rejection làm sập React tree; ứng dụng tiếp tục dùng REST. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 76. UI-REALTIME-0076 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0076 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline [UI-REALTIME-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: subscribeToNotifications bắt lỗi connection.start() an toàn khi máy chủ WebSocket trả 502/offline (HubConnection.start() reject Error).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; HubConnection.start() reject Error |
| 8 | **Kết quả mong đợi** | Khối catch xử lý êm không để unhandled rejection làm sập React tree; ứng dụng tiếp tục dùng REST. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 77. UI-REALTIME-0077 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0077 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() (contestId=3001).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; contestId=3001 |
| 8 | **Kết quả mong đợi** | Đăng ký nhóm cuộc thi 3001 ở cả 2 thời điểm và gọi LeaveContestChannel(3001) khi cleanup. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 78. UI-REALTIME-0078 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0078 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() (contestId=3001).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; contestId=3001 |
| 8 | **Kết quả mong đợi** | Đăng ký nhóm cuộc thi 3001 ở cả 2 thời điểm và gọi LeaveContestChannel(3001) khi cleanup. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 79. UI-REALTIME-0079 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0079 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() (contestId=3001).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; contestId=3001 |
| 8 | **Kết quả mong đợi** | Đăng ký nhóm cuộc thi 3001 ở cả 2 thời điểm và gọi LeaveContestChannel(3001) khi cleanup. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 80. UI-REALTIME-0080 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0080 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() [UI-REALTIME-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: subscribeToContestVotes gọi JoinContestChannel(contestId) cả khi mới start() lẫn sau onreconnected() (contestId=3001).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; contestId=3001 |
| 8 | **Kết quả mong đợi** | Đăng ký nhóm cuộc thi 3001 ở cả 2 thời điểm và gọi LeaveContestChannel(3001) khi cleanup. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 81. UI-REALTIME-0081 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0081 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager (window.PushManager=undefined).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; window.PushManager=undefined |
| 8 | **Kết quả mong đợi** | isWebPushSupported() trả false, getWebPushPermission() trả 'unsupported' mà không ném ReferenceError. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 82. UI-REALTIME-0082 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0082 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager (window.PushManager=undefined).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; window.PushManager=undefined |
| 8 | **Kết quả mong đợi** | isWebPushSupported() trả false, getWebPushPermission() trả 'unsupported' mà không ném ReferenceError. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 83. UI-REALTIME-0083 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0083 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager (window.PushManager=undefined).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; window.PushManager=undefined |
| 8 | **Kết quả mong đợi** | isWebPushSupported() trả false, getWebPushPermission() trả 'unsupported' mà không ném ReferenceError. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 84. UI-REALTIME-0084 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0084 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager [UI-REALTIME-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: isWebPushSupported() trả false an toàn khi trình duyệt thiếu Notification / serviceWorker / PushManager (window.PushManager=undefined).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; window.PushManager=undefined |
| 8 | **Kết quả mong đợi** | isWebPushSupported() trả false, getWebPushPermission() trả 'unsupported' mà không ném ReferenceError. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 85. UI-REALTIME-0085 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0085 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi (GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey}).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey} |
| 8 | **Kết quả mong đợi** | Chỉ gửi đúng 1 request HTTP duy nhất dù nhiều component cùng yêu cầu cấu hình Web Push. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 86. UI-REALTIME-0086 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0086 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi (GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey}).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey} |
| 8 | **Kết quả mong đợi** | Chỉ gửi đúng 1 request HTTP duy nhất dù nhiều component cùng yêu cầu cấu hình Web Push. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 87. UI-REALTIME-0087 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0087 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi (GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey}).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey} |
| 8 | **Kết quả mong đợi** | Chỉ gửi đúng 1 request HTTP duy nhất dù nhiều component cùng yêu cầu cấu hình Web Push. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 88. UI-REALTIME-0088 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0088 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi [UI-REALTIME-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: fetchWebPushConfig() ưu tiên GET /api/notifications/push-config và dùng chung cached promise cho nhiều lời gọi (GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey}).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; GET /notifications/push-config -> 200 {enabled:true, apiKey, vapidKey} |
| 8 | **Kết quả mong đợi** | Chỉ gửi đúng 1 request HTTP duy nhất dù nhiều component cùng yêu cầu cấu hình Web Push. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 89. UI-REALTIME-0089 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0089 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống (GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_*).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_* |
| 8 | **Kết quả mong đợi** | Dùng cấu hình VITE env nếu đủ khóa; nếu thiếu thì reset cachedWebConfigPromise=null để lần sau thử lại được. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 90. UI-REALTIME-0090 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0090 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống (GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_*).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_* |
| 8 | **Kết quả mong đợi** | Dùng cấu hình VITE env nếu đủ khóa; nếu thiếu thì reset cachedWebConfigPromise=null để lần sau thử lại được. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 91. UI-REALTIME-0091 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0091 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống (GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_*).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_* |
| 8 | **Kết quả mong đợi** | Dùng cấu hình VITE env nếu đủ khóa; nếu thiếu thì reset cachedWebConfigPromise=null để lần sau thử lại được. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 92. UI-REALTIME-0092 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0092 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống [UI-REALTIME-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: fetchWebPushConfig() fallback sang biến môi trường VITE_FIREBASE_* khi API lỗi, và xóa cache nếu cả hai đều trống (GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_*).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; GET /push-config -> 500; kiểm tra nhánh có/không có VITE_FIREBASE_* |
| 8 | **Kết quả mong đợi** | Dùng cấu hình VITE env nếu đủ khóa; nếu thiếu thì reset cachedWebConfigPromise=null để lần sau thử lại được. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 93. UI-REALTIME-0093 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0093 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' (Notification.permission='default', askPermission=false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; Notification.permission='default', askPermission=false |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'prompt' } và tuyệt đối không gọi Notification.requestPermission() làm phiền người dùng. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 94. UI-REALTIME-0094 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0094 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' (Notification.permission='default', askPermission=false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; Notification.permission='default', askPermission=false |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'prompt' } và tuyệt đối không gọi Notification.requestPermission() làm phiền người dùng. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 95. UI-REALTIME-0095 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0095 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' (Notification.permission='default', askPermission=false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; Notification.permission='default', askPermission=false |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'prompt' } và tuyệt đối không gọi Notification.requestPermission() làm phiền người dùng. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 96. UI-REALTIME-0096 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0096 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' [UI-REALTIME-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: enableWebPushNotifications({ askPermission: false }) KHÔNG tự bật hộp thoại xin quyền khi permission='default' (Notification.permission='default', askPermission=false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; Notification.permission='default', askPermission=false |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'prompt' } và tuyệt đối không gọi Notification.requestPermission() làm phiền người dùng. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 97. UI-REALTIME-0097 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0097 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') (Notification.permission='denied').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; Notification.permission='denied' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'denied' }; giao diện hiển thị hướng dẫn mở khóa quyền trình duyệt thay vì báo lỗi hệ thống. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 98. UI-REALTIME-0098 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0098 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') (Notification.permission='denied').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; Notification.permission='denied' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'denied' }; giao diện hiển thị hướng dẫn mở khóa quyền trình duyệt thay vì báo lỗi hệ thống. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 99. UI-REALTIME-0099 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0099 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') (Notification.permission='denied').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; Notification.permission='denied' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'denied' }; giao diện hiển thị hướng dẫn mở khóa quyền trình duyệt thay vì báo lỗi hệ thống. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 100. UI-REALTIME-0100 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0100 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') [UI-REALTIME-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: enableWebPushNotifications xử lý gọn khi người dùng đã chặn thông báo trên trình duyệt (permission='denied') (Notification.permission='denied').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; Notification.permission='denied' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'denied' }; giao diện hiển thị hướng dẫn mở khóa quyền trình duyệt thay vì báo lỗi hệ thống. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 101. UI-REALTIME-0101 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0101 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens (permission='granted'; getToken -> 'FCM_TOK_01').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; permission='granted'; getToken -> 'FCM_TOK_01' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/notifications/device-tokens (platform='WEB'), lưu localStorage.jamesthew_fcm_token='FCM_TOK_01' và trả { ok: true }. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 102. UI-REALTIME-0102 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0102 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens (permission='granted'; getToken -> 'FCM_TOK_01').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; permission='granted'; getToken -> 'FCM_TOK_01' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/notifications/device-tokens (platform='WEB'), lưu localStorage.jamesthew_fcm_token='FCM_TOK_01' và trả { ok: true }. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 103. UI-REALTIME-0103 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0103 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens (permission='granted'; getToken -> 'FCM_TOK_01').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; permission='granted'; getToken -> 'FCM_TOK_01' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/notifications/device-tokens (platform='WEB'), lưu localStorage.jamesthew_fcm_token='FCM_TOK_01' và trả { ok: true }. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 104. UI-REALTIME-0104 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0104 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens [UI-REALTIME-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: enableWebPushNotifications thành công: đăng ký /firebase-messaging-sw.js, lấy FCM token và POST /notifications/device-tokens (permission='granted'; getToken -> 'FCM_TOK_01').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; permission='granted'; getToken -> 'FCM_TOK_01' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/notifications/device-tokens (platform='WEB'), lưu localStorage.jamesthew_fcm_token='FCM_TOK_01' và trả { ok: true }. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 105. UI-REALTIME-0105 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0105 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng (getToken() -> '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; getToken() -> '' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'empty_token' } và không gọi API đăng ký device-tokens với token rỗng. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 106. UI-REALTIME-0106 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0106 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng (getToken() -> '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; getToken() -> '' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'empty_token' } và không gọi API đăng ký device-tokens với token rỗng. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 107. UI-REALTIME-0107 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0107 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng (getToken() -> '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; getToken() -> '' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'empty_token' } và không gọi API đăng ký device-tokens với token rỗng. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 108. UI-REALTIME-0108 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0108 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng [UI-REALTIME-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='empty_token' khi Firebase getToken trả chuỗi rỗng (getToken() -> '').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; getToken() -> '' |
| 8 | **Kết quả mong đợi** | Trả { ok: false, reason: 'empty_token' } và không gọi API đăng ký device-tokens với token rỗng. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 109. UI-REALTIME-0109 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0109 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false (messagingSdk.isSupported() -> false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; messagingSdk.isSupported() -> false |
| 8 | **Kết quả mong đợi** | Thoát sớm an toàn với { ok: false, reason: 'unsupported' }, không khởi tạo Firebase App thừa. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 110. UI-REALTIME-0110 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0110 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false (messagingSdk.isSupported() -> false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; messagingSdk.isSupported() -> false |
| 8 | **Kết quả mong đợi** | Thoát sớm an toàn với { ok: false, reason: 'unsupported' }, không khởi tạo Firebase App thừa. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 111. UI-REALTIME-0111 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0111 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false (messagingSdk.isSupported() -> false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; messagingSdk.isSupported() -> false |
| 8 | **Kết quả mong đợi** | Thoát sớm an toàn với { ok: false, reason: 'unsupported' }, không khởi tạo Firebase App thừa. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 112. UI-REALTIME-0112 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0112 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false [UI-REALTIME-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: enableWebPushNotifications trả reason='unsupported' khi firebase/messaging isSupported() trả false (messagingSdk.isSupported() -> false).<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; messagingSdk.isSupported() -> false |
| 8 | **Kết quả mong đợi** | Thoát sớm an toàn với { ok: false, reason: 'unsupported' }, không khởi tạo Firebase App thừa. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 113. UI-REALTIME-0113 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0113 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ (permission='granted' vs 'default').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; permission='granted' vs 'default' |
| 8 | **Kết quả mong đợi** | Chỉ lắng nghe tin nhắn foreground khi đã được cấp quyền và trả về hàm unsubscribe dọn dẹp chuẩn. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 114. UI-REALTIME-0114 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0114 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ (permission='granted' vs 'default').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; permission='granted' vs 'default' |
| 8 | **Kết quả mong đợi** | Chỉ lắng nghe tin nhắn foreground khi đã được cấp quyền và trả về hàm unsubscribe dọn dẹp chuẩn. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 115. UI-REALTIME-0115 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0115 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ (permission='granted' vs 'default').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; permission='granted' vs 'default' |
| 8 | **Kết quả mong đợi** | Chỉ lắng nghe tin nhắn foreground khi đã được cấp quyền và trả về hàm unsubscribe dọn dẹp chuẩn. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 116. UI-REALTIME-0116 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0116 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ [UI-REALTIME-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: subscribeForegroundWebPush chỉ gắn onMessage listener khi permission='granted' và cấu hình Firebase hợp lệ (permission='granted' vs 'default').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; permission='granted' vs 'default' |
| 8 | **Kết quả mong đợi** | Chỉ lắng nghe tin nhắn foreground khi đã được cấp quyền và trả về hàm unsubscribe dọn dẹp chuẩn. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 117. UI-REALTIME-0117 — SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0117 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chromium Desktop · Kết nối chuẩn qua Gateway] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chromium Desktop · Kết nối chuẩn qua Gateway): unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Chromium; network=online).<br>2. Thực thi kịch bản: unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout (jamesthew_fcm_token='FCM_TOK_01', authToken='JWT').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Chromium; network=online; jamesthew_fcm_token='FCM_TOK_01', authToken='JWT' |
| 8 | **Kết quả mong đợi** | Xóa khóa khỏi localStorage trước, gửi DELETE kèm Bearer authToken và nuốt lỗi mạng nếu offline để không chặn đăng xuất. Hoạt động chuẩn xác trên Chromium Desktop kết nối qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 118. UI-REALTIME-0118 — SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0118 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Firefox Desktop · Enhanced Tracking Protection] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Firefox Desktop · Enhanced Tracking Protection): unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (browser=Firefox; trackingProtection=strict).<br>2. Thực thi kịch bản: unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout (jamesthew_fcm_token='FCM_TOK_01', authToken='JWT').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | browser=Firefox; trackingProtection=strict; jamesthew_fcm_token='FCM_TOK_01', authToken='JWT' |
| 8 | **Kết quả mong đợi** | Xóa khóa khỏi localStorage trước, gửi DELETE kèm Bearer authToken và nuốt lỗi mạng nếu offline để không chặn đăng xuất. Tương thích với cơ chế cô lập storage/cookie nghiêm ngặt của Firefox mà không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 119. UI-REALTIME-0119 — SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0119 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển trạng thái Mạng chập chờn (Online -> 503 -> Khôi phục)): unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (network=flaky_503_then_recover).<br>2. Thực thi kịch bản: unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout (jamesthew_fcm_token='FCM_TOK_01', authToken='JWT').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | network=flaky_503_then_recover; jamesthew_fcm_token='FCM_TOK_01', authToken='JWT' |
| 8 | **Kết quả mong đợi** | Xóa khóa khỏi localStorage trước, gửi DELETE kèm Bearer authToken và nuốt lỗi mạng nếu offline để không chặn đăng xuất. Chịu lỗi tốt trong giai đoạn mất mạng/503 và tự khôi phục sạch ở lần gọi kế tiếp mà không kẹt promise lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 120. UI-REALTIME-0120 — SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0120 |
| 3 | **Tên kiểm thử** | SignalR & WebPush [Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)] — unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout [UI-REALTIME-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tầng kết nối realtimeClient & firebaseMessaging (Chuyển đổi phiên liên tiếp (Member A -> Logout -> Admin B)): unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo môi trường (sessionLifecycle=MemberA_to_AdminB).<br>2. Thực thi kịch bản: unregisterCurrentWebPushToken(authToken) xóa jamesthew_fcm_token và gọi DELETE /notifications/device-tokens khi logout (jamesthew_fcm_token='FCM_TOK_01', authToken='JWT').<br>3. Kiểm tra giá trị trả về, localStorage và lời gọi mạng. |
| 7 | **Dữ liệu để kiểm thử** | sessionLifecycle=MemberA_to_AdminB; jamesthew_fcm_token='FCM_TOK_01', authToken='JWT' |
| 8 | **Kết quả mong đợi** | Xóa khóa khỏi localStorage trước, gửi DELETE kèm Bearer authToken và nuốt lỗi mạng nếu offline để không chặn đăng xuất. Đảm bảo token/socket của phiên Member A được thu hồi hoàn toàn trước khi khởi tạo phiên cho Admin B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 121. UI-REALTIME-0121 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0121 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload (file=dish.jpg, type='image/jpeg', size=2MB, kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; file=dish.jpg, type='image/jpeg', size=2MB, kind='image' |
| 8 | **Kết quả mong đợi** | Hoàn tất 3 bước, gửi fetch tới Cloudinary với credentials='omit' và trả về secureUrl HTTPS hợp lệ. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 122. UI-REALTIME-0122 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0122 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload (file=dish.jpg, type='image/jpeg', size=2MB, kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; file=dish.jpg, type='image/jpeg', size=2MB, kind='image' |
| 8 | **Kết quả mong đợi** | Hoàn tất 3 bước, gửi fetch tới Cloudinary với credentials='omit' và trả về secureUrl HTTPS hợp lệ. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 123. UI-REALTIME-0123 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0123 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload (file=dish.jpg, type='image/jpeg', size=2MB, kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; file=dish.jpg, type='image/jpeg', size=2MB, kind='image' |
| 8 | **Kết quả mong đợi** | Hoàn tất 3 bước, gửi fetch tới Cloudinary với credentials='omit' và trả về secureUrl HTTPS hợp lệ. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 124. UI-REALTIME-0124 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0124 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload [UI-REALTIME-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ image/jpeg (2 MB) hoàn tất đủ 3 bước: createUploadTicket -> Cloudinary POST -> completeUpload (file=dish.jpg, type='image/jpeg', size=2MB, kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; file=dish.jpg, type='image/jpeg', size=2MB, kind='image' |
| 8 | **Kết quả mong đợi** | Hoàn tất 3 bước, gửi fetch tới Cloudinary với credentials='omit' và trả về secureUrl HTTPS hợp lệ. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 125. UI-REALTIME-0125 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0125 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Upload ảnh hợp lệ định dạng image/png và image/webp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ định dạng image/png và image/webp (type='image/png' & 'image/webp', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; type='image/png' & 'image/webp', kind='image' |
| 8 | **Kết quả mong đợi** | Cả 2 MIME thuộc ALLOWED_CONTENT_TYPES.image đều vượt qua kiểm tra client và hoàn tất lưu secureUrl. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 126. UI-REALTIME-0126 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0126 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Upload ảnh hợp lệ định dạng image/png và image/webp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ định dạng image/png và image/webp (type='image/png' & 'image/webp', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; type='image/png' & 'image/webp', kind='image' |
| 8 | **Kết quả mong đợi** | Cả 2 MIME thuộc ALLOWED_CONTENT_TYPES.image đều vượt qua kiểm tra client và hoàn tất lưu secureUrl. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 127. UI-REALTIME-0127 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0127 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Upload ảnh hợp lệ định dạng image/png và image/webp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ định dạng image/png và image/webp (type='image/png' & 'image/webp', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; type='image/png' & 'image/webp', kind='image' |
| 8 | **Kết quả mong đợi** | Cả 2 MIME thuộc ALLOWED_CONTENT_TYPES.image đều vượt qua kiểm tra client và hoàn tất lưu secureUrl. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 128. UI-REALTIME-0128 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0128 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload ảnh hợp lệ định dạng image/png và image/webp [UI-REALTIME-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Upload ảnh hợp lệ định dạng image/png và image/webp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Upload ảnh hợp lệ định dạng image/png và image/webp (type='image/png' & 'image/webp', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; type='image/png' & 'image/webp', kind='image' |
| 8 | **Kết quả mong đợi** | Cả 2 MIME thuộc ALLOWED_CONTENT_TYPES.image đều vượt qua kiểm tra client và hoàn tất lưu secureUrl. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 129. UI-REALTIME-0129 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0129 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime (type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video' |
| 8 | **Kết quả mong đợi** | Cả 3 MIME video hợp lệ đều hoàn tất luồng upload 3 bước và gắn secureUrl vào trình phát xem trước. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 130. UI-REALTIME-0130 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0130 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime (type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video' |
| 8 | **Kết quả mong đợi** | Cả 3 MIME video hợp lệ đều hoàn tất luồng upload 3 bước và gắn secureUrl vào trình phát xem trước. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 131. UI-REALTIME-0131 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0131 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime (type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video' |
| 8 | **Kết quả mong đợi** | Cả 3 MIME video hợp lệ đều hoàn tất luồng upload 3 bước và gắn secureUrl vào trình phát xem trước. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 132. UI-REALTIME-0132 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0132 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime [UI-REALTIME-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Upload video hợp lệ định dạng video/mp4, video/webm và video/quicktime (type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; type='video/mp4'\|'video/webm'\|'video/quicktime', kind='video' |
| 8 | **Kết quả mong đợi** | Cả 3 MIME video hợp lệ đều hoàn tất luồng upload 3 bước và gắn secureUrl vào trình phát xem trước. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 133. UI-REALTIME-0133 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0133 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt (type='image/svg+xml', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; type='image/svg+xml', kind='image' |
| 8 | **Kết quả mong đợi** | Ném Error('Choose a supported image or video file.') ngay tại client; phát sinh 0 request POST /api/media/upload-ticket. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 134. UI-REALTIME-0134 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0134 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt (type='image/svg+xml', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; type='image/svg+xml', kind='image' |
| 8 | **Kết quả mong đợi** | Ném Error('Choose a supported image or video file.') ngay tại client; phát sinh 0 request POST /api/media/upload-ticket. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 135. UI-REALTIME-0135 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0135 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt (type='image/svg+xml', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; type='image/svg+xml', kind='image' |
| 8 | **Kết quả mong đợi** | Ném Error('Choose a supported image or video file.') ngay tại client; phát sinh 0 request POST /api/media/upload-ticket. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 136. UI-REALTIME-0136 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0136 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt [UI-REALTIME-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp sai định dạng (image/svg+xml, image/gif, application/pdf) ngay tại trình duyệt (type='image/svg+xml', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; type='image/svg+xml', kind='image' |
| 8 | **Kết quả mong đợi** | Ném Error('Choose a supported image or video file.') ngay tại client; phát sinh 0 request POST /api/media/upload-ticket. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 137. UI-REALTIME-0137 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0137 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) (type='video/mp4', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; type='video/mp4', kind='image' |
| 8 | **Kết quả mong đợi** | Kiểm tra chéo ALLOWED_CONTENT_TYPES[kind] từ chối ngay với thông báo 'Choose a supported image or video file.'. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 138. UI-REALTIME-0138 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0138 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) (type='video/mp4', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; type='video/mp4', kind='image' |
| 8 | **Kết quả mong đợi** | Kiểm tra chéo ALLOWED_CONTENT_TYPES[kind] từ chối ngay với thông báo 'Choose a supported image or video file.'. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 139. UI-REALTIME-0139 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0139 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) (type='video/mp4', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; type='video/mp4', kind='image' |
| 8 | **Kết quả mong đợi** | Kiểm tra chéo ALLOWED_CONTENT_TYPES[kind] từ chối ngay với thông báo 'Choose a supported image or video file.'. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 140. UI-REALTIME-0140 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0140 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) [UI-REALTIME-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Chặn chọn nhầm loại media: truyền tệp video/mp4 vào ô chọn ảnh kind='image' (hoặc ngược lại) (type='video/mp4', kind='image').<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; type='video/mp4', kind='image' |
| 8 | **Kết quả mong đợi** | Kiểm tra chéo ALLOWED_CONTENT_TYPES[kind] từ chối ngay với thông báo 'Choose a supported image or video file.'. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 141. UI-REALTIME-0141 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0141 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Chặn tệp rỗng 0 byte (file.size < 1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp rỗng 0 byte (file.size < 1) (size=0 bytes).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; size=0 bytes |
| 8 | **Kết quả mong đợi** | Từ chối ngay tại client trước khi xin upload ticket và hiển thị lỗi kích thước tệp hợp lệ. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 142. UI-REALTIME-0142 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0142 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Chặn tệp rỗng 0 byte (file.size < 1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp rỗng 0 byte (file.size < 1) (size=0 bytes).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; size=0 bytes |
| 8 | **Kết quả mong đợi** | Từ chối ngay tại client trước khi xin upload ticket và hiển thị lỗi kích thước tệp hợp lệ. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 143. UI-REALTIME-0143 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0143 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Chặn tệp rỗng 0 byte (file.size < 1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp rỗng 0 byte (file.size < 1) (size=0 bytes).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; size=0 bytes |
| 8 | **Kết quả mong đợi** | Từ chối ngay tại client trước khi xin upload ticket và hiển thị lỗi kích thước tệp hợp lệ. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 144. UI-REALTIME-0144 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0144 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp rỗng 0 byte (file.size < 1) [UI-REALTIME-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Chặn tệp rỗng 0 byte (file.size < 1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp rỗng 0 byte (file.size < 1) (size=0 bytes).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; size=0 bytes |
| 8 | **Kết quả mong đợi** | Từ chối ngay tại client trước khi xin upload ticket và hiển thị lỗi kích thước tệp hợp lệ. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 145. UI-REALTIME-0145 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0145 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) (size=104857600 (100 * 1024 * 1024)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; size=104857600 (100 * 1024 * 1024) |
| 8 | **Kết quả mong đợi** | Đạt điều kiện file.size <= MAX_UPLOAD_BYTES và gọi POST /api/media/upload-ticket bình thường. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 146. UI-REALTIME-0146 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0146 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) (size=104857600 (100 * 1024 * 1024)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; size=104857600 (100 * 1024 * 1024) |
| 8 | **Kết quả mong đợi** | Đạt điều kiện file.size <= MAX_UPLOAD_BYTES và gọi POST /api/media/upload-ticket bình thường. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 147. UI-REALTIME-0147 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0147 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) (size=104857600 (100 * 1024 * 1024)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; size=104857600 (100 * 1024 * 1024) |
| 8 | **Kết quả mong đợi** | Đạt điều kiện file.size <= MAX_UPLOAD_BYTES và gọi POST /api/media/upload-ticket bình thường. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 148. UI-REALTIME-0148 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0148 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) [UI-REALTIME-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Chấp nhận tệp nằm đúng biên trên 100 MB (104,857,600 bytes) (size=104857600 (100 * 1024 * 1024)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; size=104857600 (100 * 1024 * 1024) |
| 8 | **Kết quả mong đợi** | Đạt điều kiện file.size <= MAX_UPLOAD_BYTES và gọi POST /api/media/upload-ticket bình thường. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 149. UI-REALTIME-0149 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0149 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) (size=104857601 (100MB + 1B)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; size=104857601 (100MB + 1B) |
| 8 | **Kết quả mong đợi** | Ném Error('The selected file must be at most 100 MB.') ngay ở client; không gọi API tạo ticket. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 150. UI-REALTIME-0150 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0150 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) (size=104857601 (100MB + 1B)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; size=104857601 (100MB + 1B) |
| 8 | **Kết quả mong đợi** | Ném Error('The selected file must be at most 100 MB.') ngay ở client; không gọi API tạo ticket. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 151. UI-REALTIME-0151 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0151 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) (size=104857601 (100MB + 1B)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; size=104857601 (100MB + 1B) |
| 8 | **Kết quả mong đợi** | Ném Error('The selected file must be at most 100 MB.') ngay ở client; không gọi API tạo ticket. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 152. UI-REALTIME-0152 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0152 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) [UI-REALTIME-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Chặn tệp vượt biên 100 MB + 1 byte (104,857,601 bytes) (size=104857601 (100MB + 1B)).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; size=104857601 (100MB + 1B) |
| 8 | **Kết quả mong đợi** | Ném Error('The selected file must be at most 100 MB.') ngay ở client; không gọi API tạo ticket. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 153. UI-REALTIME-0153 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0153 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId (POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'} |
| 8 | **Kết quả mong đợi** | Ném đúng thông điệp lỗi từ ticketEnvelope và dừng ngay, không gửi tệp lên Cloudinary. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 154. UI-REALTIME-0154 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0154 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId (POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'} |
| 8 | **Kết quả mong đợi** | Ném đúng thông điệp lỗi từ ticketEnvelope và dừng ngay, không gửi tệp lên Cloudinary. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 155. UI-REALTIME-0155 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0155 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId (POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'} |
| 8 | **Kết quả mong đợi** | Ném đúng thông điệp lỗi từ ticketEnvelope và dừng ngay, không gửi tệp lên Cloudinary. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 156. UI-REALTIME-0156 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0156 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId [UI-REALTIME-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Bước 1 createUploadTicket trả success=false hoặc thiếu uploadUrl/fields/ticketId (POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; POST /media/upload-ticket -> 200 {success:false, message:'Storage quota exceeded'} |
| 8 | **Kết quả mong đợi** | Ném đúng thông điệp lỗi từ ticketEnvelope và dừng ngay, không gửi tệp lên Cloudinary. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 157. UI-REALTIME-0157 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0157 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) (fetch(uploadUrl) -> TypeError Failed to fetch).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; fetch(uploadUrl) -> TypeError Failed to fetch |
| 8 | **Kết quả mong đợi** | Ném Error('Could not reach Cloudinary. Check your connection and try again.') và KHÔNG gọi bước 3 completeUpload. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 158. UI-REALTIME-0158 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0158 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) (fetch(uploadUrl) -> TypeError Failed to fetch).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; fetch(uploadUrl) -> TypeError Failed to fetch |
| 8 | **Kết quả mong đợi** | Ném Error('Could not reach Cloudinary. Check your connection and try again.') và KHÔNG gọi bước 3 completeUpload. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 159. UI-REALTIME-0159 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0159 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) (fetch(uploadUrl) -> TypeError Failed to fetch).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; fetch(uploadUrl) -> TypeError Failed to fetch |
| 8 | **Kết quả mong đợi** | Ném Error('Could not reach Cloudinary. Check your connection and try again.') và KHÔNG gọi bước 3 completeUpload. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 160. UI-REALTIME-0160 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0160 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) [UI-REALTIME-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST đứt kết nối mạng giữa chừng (fetch reject TypeError) (fetch(uploadUrl) -> TypeError Failed to fetch).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; fetch(uploadUrl) -> TypeError Failed to fetch |
| 8 | **Kết quả mong đợi** | Ném Error('Could not reach Cloudinary. Check your connection and try again.') và KHÔNG gọi bước 3 completeUpload. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 161. UI-REALTIME-0161 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0161 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() (Cloudinary treo > 300000ms -> AbortError).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; Cloudinary treo > 300000ms -> AbortError |
| 8 | **Kết quả mong đợi** | Ném Error('The upload timed out. Please try again with a smaller file.') và dọn clearTimeout trong khối finally. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 162. UI-REALTIME-0162 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0162 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() (Cloudinary treo > 300000ms -> AbortError).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; Cloudinary treo > 300000ms -> AbortError |
| 8 | **Kết quả mong đợi** | Ném Error('The upload timed out. Please try again with a smaller file.') và dọn clearTimeout trong khối finally. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 163. UI-REALTIME-0163 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0163 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() (Cloudinary treo > 300000ms -> AbortError).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; Cloudinary treo > 300000ms -> AbortError |
| 8 | **Kết quả mong đợi** | Ném Error('The upload timed out. Please try again with a smaller file.') và dọn clearTimeout trong khối finally. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 164. UI-REALTIME-0164 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0164 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() [UI-REALTIME-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary POST quá hạn 5 phút (300,000ms) kích hoạt AbortController.abort() (Cloudinary treo > 300000ms -> AbortError).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; Cloudinary treo > 300000ms -> AbortError |
| 8 | **Kết quả mong đợi** | Ném Error('The upload timed out. Please try again with a smaller file.') và dọn clearTimeout trong khối finally. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 165. UI-REALTIME-0165 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0165 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature (Cloudinary HTTP 400 {error:{message:'Invalid signature'}}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; Cloudinary HTTP 400 {error:{message:'Invalid signature'}} |
| 8 | **Kết quả mong đợi** | Báo đúng lỗi từ Cloudinary và tuyệt đối KHÔNG gọi completeUpload lên backend nội bộ. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 166. UI-REALTIME-0166 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0166 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature (Cloudinary HTTP 400 {error:{message:'Invalid signature'}}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; Cloudinary HTTP 400 {error:{message:'Invalid signature'}} |
| 8 | **Kết quả mong đợi** | Báo đúng lỗi từ Cloudinary và tuyệt đối KHÔNG gọi completeUpload lên backend nội bộ. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 167. UI-REALTIME-0167 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0167 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature (Cloudinary HTTP 400 {error:{message:'Invalid signature'}}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; Cloudinary HTTP 400 {error:{message:'Invalid signature'}} |
| 8 | **Kết quả mong đợi** | Báo đúng lỗi từ Cloudinary và tuyệt đối KHÔNG gọi completeUpload lên backend nội bộ. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 168. UI-REALTIME-0168 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0168 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature [UI-REALTIME-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Bước 2 Cloudinary trả HTTP 400/500 hoặc JSON thiếu chữ ký xác thực signature (Cloudinary HTTP 400 {error:{message:'Invalid signature'}}).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; Cloudinary HTTP 400 {error:{message:'Invalid signature'}} |
| 8 | **Kết quả mong đợi** | Báo đúng lỗi từ Cloudinary và tuyệt đối KHÔNG gọi completeUpload lên backend nội bộ. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 169. UI-REALTIME-0169 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0169 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) (POST /media/upload-ticket/:id/complete -> 400).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; POST /media/upload-ticket/:id/complete -> 400 |
| 8 | **Kết quả mong đợi** | Ném Error('Could not verify the uploaded file.'); giao diện không gắn URL chưa xác minh vào bài viết. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 170. UI-REALTIME-0170 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0170 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) (POST /media/upload-ticket/:id/complete -> 400).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; POST /media/upload-ticket/:id/complete -> 400 |
| 8 | **Kết quả mong đợi** | Ném Error('Could not verify the uploaded file.'); giao diện không gắn URL chưa xác minh vào bài viết. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 171. UI-REALTIME-0171 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0171 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) (POST /media/upload-ticket/:id/complete -> 400).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; POST /media/upload-ticket/:id/complete -> 400 |
| 8 | **Kết quả mong đợi** | Ném Error('Could not verify the uploaded file.'); giao diện không gắn URL chưa xác minh vào bài viết. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 172. UI-REALTIME-0172 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0172 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) [UI-REALTIME-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Bước 3 completeUpload trả lỗi xác minh chữ ký hoặc thiếu secureUrl (400/500) (POST /media/upload-ticket/:id/complete -> 400).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; POST /media/upload-ticket/:id/complete -> 400 |
| 8 | **Kết quả mong đợi** | Ném Error('Could not verify the uploaded file.'); giao diện không gắn URL chưa xác minh vào bài viết. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 173. UI-REALTIME-0173 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0173 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' (Inspect fetch init options trong mediaUpload.js L41).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; Inspect fetch init options trong mediaUpload.js L41 |
| 8 | **Kết quả mong đợi** | Cookie phiên HttpOnly của hệ thống nội bộ tuyệt đối không bị đính kèm sang domain bên thứ ba Cloudinary. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 174. UI-REALTIME-0174 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0174 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' (Inspect fetch init options trong mediaUpload.js L41).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; Inspect fetch init options trong mediaUpload.js L41 |
| 8 | **Kết quả mong đợi** | Cookie phiên HttpOnly của hệ thống nội bộ tuyệt đối không bị đính kèm sang domain bên thứ ba Cloudinary. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 175. UI-REALTIME-0175 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0175 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' (Inspect fetch init options trong mediaUpload.js L41).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; Inspect fetch init options trong mediaUpload.js L41 |
| 8 | **Kết quả mong đợi** | Cookie phiên HttpOnly của hệ thống nội bộ tuyệt đối không bị đính kèm sang domain bên thứ ba Cloudinary. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 176. UI-REALTIME-0176 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0176 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' [UI-REALTIME-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Kiểm chứng cô lập bảo mật: request fetch sang Cloudinary luôn đặt credentials='omit' (Inspect fetch init options trong mediaUpload.js L41).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; Inspect fetch init options trong mediaUpload.js L41 |
| 8 | **Kết quả mong đợi** | Cookie phiên HttpOnly của hệ thống nội bộ tuyệt đối không bị đính kèm sang domain bên thứ ba Cloudinary. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 177. UI-REALTIME-0177 — MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0177 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage (/my-recipes) · Member đăng công thức] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage (/my-recipes) · Member đăng công thức): Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; role='MEMBER').<br>2. Chọn tệp và thực hiện kịch bản: Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI (Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; role='MEMBER'; Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công |
| 8 | **Kết quả mong đợi** | Xóa sạch uploadError của lần lỗi trước, mở khóa lại nút lưu và cập nhật đúng secureUrl mới. Trên modal tạo/sửa của Member tại /my-recipes, nút Save và phím Escape được bảo vệ đúng theo tiến trình upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 178. UI-REALTIME-0178 — MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0178 |
| 3 | **Tên kiểm thử** | MediaUpload [Chef Studio (/chef) · Resident Chef cập nhật media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (Chef Studio (/chef) · Resident Chef cập nhật media): Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/chef'; role='CHEF').<br>2. Chọn tệp và thực hiện kịch bản: Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI (Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/chef'; role='CHEF'; Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công |
| 8 | **Kết quả mong đợi** | Xóa sạch uploadError của lần lỗi trước, mở khóa lại nút lưu và cập nhật đúng secureUrl mới. Trên Chef Studio (/chef), tiến trình upload đồng bộ chính xác với RecipeVideoField và ảnh đại diện món ăn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 179. UI-REALTIME-0179 — MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0179 |
| 3 | **Tên kiểm thử** | MediaUpload [AdminRecipeModal (/admin?tab=recipes) · Admin tải media] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (AdminRecipeModal (/admin?tab=recipes) · Admin tải media): Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/admin?tab=recipes'; role='ADMIN').<br>2. Chọn tệp và thực hiện kịch bản: Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI (Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/admin?tab=recipes'; role='ADMIN'; Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công |
| 8 | **Kết quả mong đợi** | Xóa sạch uploadError của lần lỗi trước, mở khóa lại nút lưu và cập nhật đúng secureUrl mới. Trong AdminRecipeModal của bảng quản trị, cờ uploadingRecipeVideo/uploadingImage đồng bộ chặt với nút lưu công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |

### 180. UI-REALTIME-0180 — MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-REALTIME-0180 |
| 3 | **Tên kiểm thử** | MediaUpload [MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao] — Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI [UI-REALTIME-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử luồng upload media 3 bước trên (MyRecipesPage trên Mobile 360x800 · Mạng 4G độ trễ cao): Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); SignalR HubConnection (/hub/notifications, /hub/contests), Firebase Web Push SDK (Notification API + Service Worker /firebase-messaging-sw.js), và Cloudinary 3-step mediaUpload. |
| 6 | **Các bước thực hiện** | 1. Mở biểu mẫu upload tại (surface='/my-recipes'; viewport=360x800; network=slow_4g).<br>2. Chọn tệp và thực hiện kịch bản: Thử lại upload tệp hợp lệ ngay sau một lần thất bại ở bước 2/3 khôi phục sạch trạng thái UI (Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công).<br>3. Kiểm tra 3 bước API, cờ khóa nút lưu và hiển thị kết quả. |
| 7 | **Dữ liệu để kiểm thử** | surface='/my-recipes'; viewport=360x800; network=slow_4g; Lần 1 lỗi mạng -> chọn lại tệp -> Lần 2 thành công |
| 8 | **Kết quả mong đợi** | Xóa sạch uploadError của lần lỗi trước, mở khóa lại nút lưu và cập nhật đúng secureUrl mới. Trên màn hình Mobile 360x800 mạng chậm, chỉ báo đang tải và thông báo lỗi/thành công hiển thị rõ, không tràn khung modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu NotificationDropdown.jsx, realtimeClient.js, firebaseMessaging.js, mediaUpload.js. |
