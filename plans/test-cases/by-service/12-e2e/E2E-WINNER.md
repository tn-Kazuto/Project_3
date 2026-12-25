# E2E-WINNER — Hành trình công bố người thắng cuộc (`SelectWinner`), đóng cuộc thi nguyên tử & Fanout đa kênh (`contest.announced`)

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `AdminContestsTab`, `AdminAnnouncementsTab` -> Gateway -> `AnnouncementApplicationService` (`contest-service:5004`) -> RabbitMQ `contest.announced` -> `NotificationQueue` & `BackendContestQueue` -> `/contests` Podium & `/announcements#dispatch-id`
- **Mã nguồn đối chiếu:** `services/contest/Services/AnnouncementApplicationService.cs`, `services/notification/Services/NotificationEventProcessor.cs`, `backend/Services/EventBus/RabbitMqConsumerWorker.cs`
- **Fixture & Topo kiểm thử:** Transaction đóng contest + tạo Announcement + ghi Outbox, lũy đẳng khi gọi `SelectWinner` 2 lần, thông báo riêng `'Grand Champion Honors!'` cho Member thắng giải vs xử lý an toàn cho Guest thắng giải.
- **Tổng số test case:** **100** (`Critical`: 70 · `Major`: 25 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-WINNER-0001` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0001] | Critical | Untested |
| 2 | `E2E-WINNER-0002` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0002] | Critical | Untested |
| 3 | `E2E-WINNER-0003` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0003] | Critical | Untested |
| 4 | `E2E-WINNER-0004` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0004] | Critical | Untested |
| 5 | `E2E-WINNER-0005` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0005] | Critical | Untested |
| 6 | `E2E-WINNER-0006` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0006] | Critical | Untested |
| 7 | `E2E-WINNER-0007` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0007] | Critical | Untested |
| 8 | `E2E-WINNER-0008` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0008] | Critical | Untested |
| 9 | `E2E-WINNER-0009` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0009] | Critical | Untested |
| 10 | `E2E-WINNER-0010` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0010] | Critical | Untested |
| 11 | `E2E-WINNER-0011` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0011] | Critical | Untested |
| 12 | `E2E-WINNER-0012` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0012] | Critical | Untested |
| 13 | `E2E-WINNER-0013` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0013] | Critical | Untested |
| 14 | `E2E-WINNER-0014` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0014] | Critical | Untested |
| 15 | `E2E-WINNER-0015` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0015] | Critical | Untested |
| 16 | `E2E-WINNER-0016` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0016] | Critical | Untested |
| 17 | `E2E-WINNER-0017` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0017] | Critical | Untested |
| 18 | `E2E-WINNER-0018` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0018] | Critical | Untested |
| 19 | `E2E-WINNER-0019` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0019] | Critical | Untested |
| 20 | `E2E-WINNER-0020` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0020] | Critical | Untested |
| 21 | `E2E-WINNER-0021` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0021] | Critical | Untested |
| 22 | `E2E-WINNER-0022` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0022] | Critical | Untested |
| 23 | `E2E-WINNER-0023` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0023] | Critical | Untested |
| 24 | `E2E-WINNER-0024` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0024] | Critical | Untested |
| 25 | `E2E-WINNER-0025` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0025] | Critical | Untested |
| 26 | `E2E-WINNER-0026` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0026] | Major | Untested |
| 27 | `E2E-WINNER-0027` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0027] | Major | Untested |
| 28 | `E2E-WINNER-0028` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0028] | Major | Untested |
| 29 | `E2E-WINNER-0029` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0029] | Major | Untested |
| 30 | `E2E-WINNER-0030` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0030] | Major | Untested |
| 31 | `E2E-WINNER-0031` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0031] | Critical | Untested |
| 32 | `E2E-WINNER-0032` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0032] | Critical | Untested |
| 33 | `E2E-WINNER-0033` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0033] | Critical | Untested |
| 34 | `E2E-WINNER-0034` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0034] | Critical | Untested |
| 35 | `E2E-WINNER-0035` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0035] | Critical | Untested |
| 36 | `E2E-WINNER-0036` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0036] | Major | Untested |
| 37 | `E2E-WINNER-0037` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0037] | Major | Untested |
| 38 | `E2E-WINNER-0038` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0038] | Major | Untested |
| 39 | `E2E-WINNER-0039` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0039] | Major | Untested |
| 40 | `E2E-WINNER-0040` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0040] | Major | Untested |
| 41 | `E2E-WINNER-0041` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0041] | Critical | Untested |
| 42 | `E2E-WINNER-0042` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0042] | Critical | Untested |
| 43 | `E2E-WINNER-0043` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0043] | Critical | Untested |
| 44 | `E2E-WINNER-0044` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0044] | Critical | Untested |
| 45 | `E2E-WINNER-0045` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0045] | Critical | Untested |
| 46 | `E2E-WINNER-0046` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0046] | Major | Untested |
| 47 | `E2E-WINNER-0047` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0047] | Major | Untested |
| 48 | `E2E-WINNER-0048` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0048] | Major | Untested |
| 49 | `E2E-WINNER-0049` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0049] | Major | Untested |
| 50 | `E2E-WINNER-0050` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0050] | Major | Untested |
| 51 | `E2E-WINNER-0051` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0051] | Critical | Untested |
| 52 | `E2E-WINNER-0052` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0052] | Critical | Untested |
| 53 | `E2E-WINNER-0053` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0053] | Critical | Untested |
| 54 | `E2E-WINNER-0054` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0054] | Critical | Untested |
| 55 | `E2E-WINNER-0055` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0055] | Critical | Untested |
| 56 | `E2E-WINNER-0056` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0056] | Critical | Untested |
| 57 | `E2E-WINNER-0057` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0057] | Critical | Untested |
| 58 | `E2E-WINNER-0058` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0058] | Critical | Untested |
| 59 | `E2E-WINNER-0059` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0059] | Critical | Untested |
| 60 | `E2E-WINNER-0060` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0060] | Critical | Untested |
| 61 | `E2E-WINNER-0061` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0061] | Major | Untested |
| 62 | `E2E-WINNER-0062` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0062] | Major | Untested |
| 63 | `E2E-WINNER-0063` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0063] | Major | Untested |
| 64 | `E2E-WINNER-0064` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0064] | Major | Untested |
| 65 | `E2E-WINNER-0065` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0065] | Major | Untested |
| 66 | `E2E-WINNER-0066` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0066] | Critical | Untested |
| 67 | `E2E-WINNER-0067` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0067] | Critical | Untested |
| 68 | `E2E-WINNER-0068` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0068] | Critical | Untested |
| 69 | `E2E-WINNER-0069` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0069] | Critical | Untested |
| 70 | `E2E-WINNER-0070` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0070] | Critical | Untested |
| 71 | `E2E-WINNER-0071` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0071] | Critical | Untested |
| 72 | `E2E-WINNER-0072` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0072] | Critical | Untested |
| 73 | `E2E-WINNER-0073` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0073] | Critical | Untested |
| 74 | `E2E-WINNER-0074` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0074] | Critical | Untested |
| 75 | `E2E-WINNER-0075` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0075] | Critical | Untested |
| 76 | `E2E-WINNER-0076` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0076] | Major | Untested |
| 77 | `E2E-WINNER-0077` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0077] | Major | Untested |
| 78 | `E2E-WINNER-0078` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0078] | Major | Untested |
| 79 | `E2E-WINNER-0079` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0079] | Major | Untested |
| 80 | `E2E-WINNER-0080` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0080] | Major | Untested |
| 81 | `E2E-WINNER-0081` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0081] | Critical | Untested |
| 82 | `E2E-WINNER-0082` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0082] | Critical | Untested |
| 83 | `E2E-WINNER-0083` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0083] | Critical | Untested |
| 84 | `E2E-WINNER-0084` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0084] | Critical | Untested |
| 85 | `E2E-WINNER-0085` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0085] | Critical | Untested |
| 86 | `E2E-WINNER-0086` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0086] | Minor | Untested |
| 87 | `E2E-WINNER-0087` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0087] | Minor | Untested |
| 88 | `E2E-WINNER-0088` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0088] | Minor | Untested |
| 89 | `E2E-WINNER-0089` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0089] | Minor | Untested |
| 90 | `E2E-WINNER-0090` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0090] | Minor | Untested |
| 91 | `E2E-WINNER-0091` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0091] | Critical | Untested |
| 92 | `E2E-WINNER-0092` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0092] | Critical | Untested |
| 93 | `E2E-WINNER-0093` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0093] | Critical | Untested |
| 94 | `E2E-WINNER-0094` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0094] | Critical | Untested |
| 95 | `E2E-WINNER-0095` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0095] | Critical | Untested |
| 96 | `E2E-WINNER-0096` | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0096] | Critical | Untested |
| 97 | `E2E-WINNER-0097` | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0097] | Critical | Untested |
| 98 | `E2E-WINNER-0098` | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0098] | Critical | Untested |
| 99 | `E2E-WINNER-0099` | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0099] | Critical | Untested |
| 100 | `E2E-WINNER-0100` | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-WINNER-0001 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0001 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL (entryId=4001 thuộc contestId=3001 đang mở) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); entryId=4001 thuộc contestId=3001 đang mở |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `entry.IsWinner = true`, `contest.IsActive = false`, bản ghi `AnnouncementRecord` tự động tạo mới, và `ContestOutboxMessage` (`contest.announced`) được commit nguyên tử trong `JamesThewContestDb`. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 2. E2E-WINNER-0002 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0002 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL (entryId=4001 thuộc contestId=3001 đang mở) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); entryId=4001 thuộc contestId=3001 đang mở |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `entry.IsWinner = true`, `contest.IsActive = false`, bản ghi `AnnouncementRecord` tự động tạo mới, và `ContestOutboxMessage` (`contest.announced`) được commit nguyên tử trong `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 3. E2E-WINNER-0003 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0003 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL (entryId=4001 thuộc contestId=3001 đang mở) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); entryId=4001 thuộc contestId=3001 đang mở |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `entry.IsWinner = true`, `contest.IsActive = false`, bản ghi `AnnouncementRecord` tự động tạo mới, và `ContestOutboxMessage` (`contest.announced`) được commit nguyên tử trong `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 4. E2E-WINNER-0004 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0004 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL (entryId=4001 thuộc contestId=3001 đang mở) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); entryId=4001 thuộc contestId=3001 đang mở |
| 8 | **Kết quả mong đợi** | Khi 'Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `entry.IsWinner = true`, `contest.IsActive = false`, bản ghi `AnnouncementRecord` tự động tạo mới, và `ContestOutboxMessage` (`contest.announced`) được commit nguyên tử trong `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 5. E2E-WINNER-0005 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0005 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL [E2E-WINNER-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Admin bấm Select Winner trên `/admin?tab=contests` (`PUT /api/contests/entries/{entryId}/winner`): đóng cuộc thi, tạo Announcement và ghi Outbox trong 1 Transaction SQL (entryId=4001 thuộc contestId=3001 đang mở) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); entryId=4001 thuộc contestId=3001 đang mở |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `entry.IsWinner = true`, `contest.IsActive = false`, bản ghi `AnnouncementRecord` tự động tạo mới, và `ContestOutboxMessage` (`contest.announced`) được commit nguyên tử trong `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 6. E2E-WINNER-0006 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0006 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc (Gọi lặp `SelectWinnerAsync(4001)` 2 lần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Gọi lặp `SelectWinnerAsync(4001)` 2 lần |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `AnnouncementApplicationService` kiểm tra `Announcements.FirstOrDefaultAsync(item => item.WinnerEntryId == entryId)` đã tồn tại -> KHÔNG tạo bản tin Announcement thứ 2 và KHÔNG phát lặp Outbox `contest.announced`! Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 7. E2E-WINNER-0007 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0007 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc (Gọi lặp `SelectWinnerAsync(4001)` 2 lần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Gọi lặp `SelectWinnerAsync(4001)` 2 lần |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `AnnouncementApplicationService` kiểm tra `Announcements.FirstOrDefaultAsync(item => item.WinnerEntryId == entryId)` đã tồn tại -> KHÔNG tạo bản tin Announcement thứ 2 và KHÔNG phát lặp Outbox `contest.announced`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 8. E2E-WINNER-0008 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0008 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc (Gọi lặp `SelectWinnerAsync(4001)` 2 lần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Gọi lặp `SelectWinnerAsync(4001)` 2 lần |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `AnnouncementApplicationService` kiểm tra `Announcements.FirstOrDefaultAsync(item => item.WinnerEntryId == entryId)` đã tồn tại -> KHÔNG tạo bản tin Announcement thứ 2 và KHÔNG phát lặp Outbox `contest.announced`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 9. E2E-WINNER-0009 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0009 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc (Gọi lặp `SelectWinnerAsync(4001)` 2 lần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Gọi lặp `SelectWinnerAsync(4001)` 2 lần |
| 8 | **Kết quả mong đợi** | Khi 'Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `AnnouncementApplicationService` kiểm tra `Announcements.FirstOrDefaultAsync(item => item.WinnerEntryId == entryId)` đã tồn tại -> KHÔNG tạo bản tin Announcement thứ 2 và KHÔNG phát lặp Outbox `contest.announced`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 10. E2E-WINNER-0010 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0010 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc [E2E-WINNER-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) khi Admin gọi `PUT /api/contests/entries/{entryId}/winner` lần thứ 2 cho cùng bài thắng cuộc (Gọi lặp `SelectWinnerAsync(4001)` 2 lần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Gọi lặp `SelectWinnerAsync(4001)` 2 lần |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `AnnouncementApplicationService` kiểm tra `Announcements.FirstOrDefaultAsync(item => item.WinnerEntryId == entryId)` đã tồn tại -> KHÔNG tạo bản tin Announcement thứ 2 và KHÔNG phát lặp Outbox `contest.announced`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 11. E2E-WINNER-0011 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0011 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng (Winner là Member Active (UserId=108) đang mở trình duyệt) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Winner là Member Active (UserId=108) đang mở trình duyệt |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `NotificationEventProcessor.ProcessContestWinnerAsync` tạo thông báo riêng `'Grand Champion Honors!'` cho UserId=108, đẩy toast live qua SignalR `/hub/notifications` và gửi email chúc mừng qua `IEmailDispatcher`. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 12. E2E-WINNER-0012 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0012 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng (Winner là Member Active (UserId=108) đang mở trình duyệt) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Winner là Member Active (UserId=108) đang mở trình duyệt |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `NotificationEventProcessor.ProcessContestWinnerAsync` tạo thông báo riêng `'Grand Champion Honors!'` cho UserId=108, đẩy toast live qua SignalR `/hub/notifications` và gửi email chúc mừng qua `IEmailDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 13. E2E-WINNER-0013 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0013 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng (Winner là Member Active (UserId=108) đang mở trình duyệt) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Winner là Member Active (UserId=108) đang mở trình duyệt |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `NotificationEventProcessor.ProcessContestWinnerAsync` tạo thông báo riêng `'Grand Champion Honors!'` cho UserId=108, đẩy toast live qua SignalR `/hub/notifications` và gửi email chúc mừng qua `IEmailDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 14. E2E-WINNER-0014 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0014 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng (Winner là Member Active (UserId=108) đang mở trình duyệt) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Winner là Member Active (UserId=108) đang mở trình duyệt |
| 8 | **Kết quả mong đợi** | Khi 'Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `NotificationEventProcessor.ProcessContestWinnerAsync` tạo thông báo riêng `'Grand Champion Honors!'` cho UserId=108, đẩy toast live qua SignalR `/hub/notifications` và gửi email chúc mừng qua `IEmailDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 15. E2E-WINNER-0015 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0015 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng [E2E-WINNER-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Người chiến thắng là Member nhận thông báo vinh danh riêng `'Grand Champion Honors!'` kèm thông báo chung + Email chúc mừng (Winner là Member Active (UserId=108) đang mở trình duyệt) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Winner là Member Active (UserId=108) đang mở trình duyệt |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `NotificationEventProcessor.ProcessContestWinnerAsync` tạo thông báo riêng `'Grand Champion Honors!'` cho UserId=108, đẩy toast live qua SignalR `/hub/notifications` và gửi email chúc mừng qua `IEmailDispatcher`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 16. E2E-WINNER-0016 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0016 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` (3 Member Active, 1 Member Expired trong hệ thống) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); 3 Member Active, 1 Member Expired trong hệ thống |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: 3 Member Active đều nhận thông báo vinh danh nhà vô địch; Member Expired không bị gửi thông báo dành riêng cho thuê bao trả phí. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 17. E2E-WINNER-0017 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0017 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` (3 Member Active, 1 Member Expired trong hệ thống) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); 3 Member Active, 1 Member Expired trong hệ thống |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: 3 Member Active đều nhận thông báo vinh danh nhà vô địch; Member Expired không bị gửi thông báo dành riêng cho thuê bao trả phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 18. E2E-WINNER-0018 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0018 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` (3 Member Active, 1 Member Expired trong hệ thống) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); 3 Member Active, 1 Member Expired trong hệ thống |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: 3 Member Active đều nhận thông báo vinh danh nhà vô địch; Member Expired không bị gửi thông báo dành riêng cho thuê bao trả phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 19. E2E-WINNER-0019 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0019 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` (3 Member Active, 1 Member Expired trong hệ thống) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); 3 Member Active, 1 Member Expired trong hệ thống |
| 8 | **Kết quả mong đợi** | Khi 'Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: 3 Member Active đều nhận thông báo vinh danh nhà vô địch; Member Expired không bị gửi thông báo dành riêng cho thuê bao trả phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 20. E2E-WINNER-0020 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0020 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` [E2E-WINNER-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Toàn bộ Member đang có gói Active nhận thông báo `'A new culinary contest champion has been crowned'` dẫn tới `/announcements` (3 Member Active, 1 Member Expired trong hệ thống) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); 3 Member Active, 1 Member Expired trong hệ thống |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: 3 Member Active đều nhận thông báo vinh danh nhà vô địch; Member Expired không bị gửi thông báo dành riêng cho thuê bao trả phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 21. E2E-WINNER-0021 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0021 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification (WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `ProcessContestWinnerAsync` kiểm tra `if (message.WinnerUserId is int winnerUserId)` an toàn, vẫn thông báo tới cộng đồng Member Active và gửi email tới `marco@qa.local`. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 22. E2E-WINNER-0022 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0022 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification (WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `ProcessContestWinnerAsync` kiểm tra `if (message.WinnerUserId is int winnerUserId)` an toàn, vẫn thông báo tới cộng đồng Member Active và gửi email tới `marco@qa.local`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 23. E2E-WINNER-0023 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0023 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification (WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `ProcessContestWinnerAsync` kiểm tra `if (message.WinnerUserId is int winnerUserId)` an toàn, vẫn thông báo tới cộng đồng Member Active và gửi email tới `marco@qa.local`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 24. E2E-WINNER-0024 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0024 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification (WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'` |
| 8 | **Kết quả mong đợi** | Khi 'Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `ProcessContestWinnerAsync` kiểm tra `if (message.WinnerUserId is int winnerUserId)` an toàn, vẫn thông báo tới cộng đồng Member Active và gửi email tới `marco@qa.local`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 25. E2E-WINNER-0025 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0025 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification [E2E-WINNER-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Người chiến thắng là Guest (không có `WinnerUserId`, chỉ có `guestName` + `guestEmail`): gửi Email vinh danh mà không văng lỗi NullReference khi tạo inbox notification (WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); WinnerEntry có `UserId = null`, `GuestName = 'Chef Marco'`, `GuestEmail = 'marco@qa.local'` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `ProcessContestWinnerAsync` kiểm tra `if (message.WinnerUserId is int winnerUserId)` an toàn, vẫn thông báo tới cộng đồng Member Active và gửi email tới `marco@qa.local`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 26. E2E-WINNER-0026 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0026 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc (Outbox `contest.announced` phát lên exchange `jamesthew.events`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Outbox `contest.announced` phát lên exchange `jamesthew.events` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Cả `jamesthew.notification.queue` lẫn `jamesthew.contest.queue` trên `backend` đều nhận và ACK bản tin sạch, 0 message rơi vào DLQ. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 27. E2E-WINNER-0027 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0027 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc (Outbox `contest.announced` phát lên exchange `jamesthew.events`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Outbox `contest.announced` phát lên exchange `jamesthew.events` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Cả `jamesthew.notification.queue` lẫn `jamesthew.contest.queue` trên `backend` đều nhận và ACK bản tin sạch, 0 message rơi vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 28. E2E-WINNER-0028 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0028 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc (Outbox `contest.announced` phát lên exchange `jamesthew.events`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Outbox `contest.announced` phát lên exchange `jamesthew.events` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Cả `jamesthew.notification.queue` lẫn `jamesthew.contest.queue` trên `backend` đều nhận và ACK bản tin sạch, 0 message rơi vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 29. E2E-WINNER-0029 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0029 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc (Outbox `contest.announced` phát lên exchange `jamesthew.events`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Outbox `contest.announced` phát lên exchange `jamesthew.events` |
| 8 | **Kết quả mong đợi** | Khi 'Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Cả `jamesthew.notification.queue` lẫn `jamesthew.contest.queue` trên `backend` đều nhận và ACK bản tin sạch, 0 message rơi vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 30. E2E-WINNER-0030 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0030 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc [E2E-WINNER-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Đồng bộ Fanout sang `backend` Identity (`jamesthew.contest.queue` bind `contest.*`) khi công bố người thắng cuộc (Outbox `contest.announced` phát lên exchange `jamesthew.events`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Outbox `contest.announced` phát lên exchange `jamesthew.events` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Cả `jamesthew.notification.queue` lẫn `jamesthew.contest.queue` trên `backend` đều nhận và ACK bản tin sạch, 0 message rơi vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 31. E2E-WINNER-0031 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0031 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` (Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Cuộc thi chuyển sang trạng thái đã kết thúc (`IsActive=false`), chặn nộp bài/vote mới, và hiển thị nổi bật tên nhà vô địch cùng tác phẩm thắng giải. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 32. E2E-WINNER-0032 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0032 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` (Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Cuộc thi chuyển sang trạng thái đã kết thúc (`IsActive=false`), chặn nộp bài/vote mới, và hiển thị nổi bật tên nhà vô địch cùng tác phẩm thắng giải. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 33. E2E-WINNER-0033 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0033 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` (Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Cuộc thi chuyển sang trạng thái đã kết thúc (`IsActive=false`), chặn nộp bài/vote mới, và hiển thị nổi bật tên nhà vô địch cùng tác phẩm thắng giải. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 34. E2E-WINNER-0034 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0034 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` (Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi 'Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Cuộc thi chuyển sang trạng thái đã kết thúc (`IsActive=false`), chặn nộp bài/vote mới, và hiển thị nổi bật tên nhà vô địch cùng tác phẩm thắng giải. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 35. E2E-WINNER-0035 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0035 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` [E2E-WINNER-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Hiển thị tức thì trên bục vinh danh Champions Podium của `/contests` và banner Winner của `/contests/3001` (Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Mở `/contests` và `/contests/3001` ngay sau khi Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Cuộc thi chuyển sang trạng thái đã kết thúc (`IsActive=false`), chặn nộp bài/vote mới, và hiển thị nổi bật tên nhà vô địch cùng tác phẩm thắng giải. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 36. E2E-WINNER-0036 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0036 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` (Truy cập `/announcements#dispatch-{newId}`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Truy cập `/announcements#dispatch-{newId}` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `SpotlightBar` tăng `honoreesCount` +1; deep-link hash tự mở đúng bằng chứng nhận vinh danh của người chiến thắng. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 37. E2E-WINNER-0037 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0037 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` (Truy cập `/announcements#dispatch-{newId}`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Truy cập `/announcements#dispatch-{newId}` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `SpotlightBar` tăng `honoreesCount` +1; deep-link hash tự mở đúng bằng chứng nhận vinh danh của người chiến thắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 38. E2E-WINNER-0038 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0038 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` (Truy cập `/announcements#dispatch-{newId}`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Truy cập `/announcements#dispatch-{newId}` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `SpotlightBar` tăng `honoreesCount` +1; deep-link hash tự mở đúng bằng chứng nhận vinh danh của người chiến thắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 39. E2E-WINNER-0039 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0039 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` (Truy cập `/announcements#dispatch-{newId}`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Truy cập `/announcements#dispatch-{newId}` |
| 8 | **Kết quả mong đợi** | Khi 'Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `SpotlightBar` tăng `honoreesCount` +1; deep-link hash tự mở đúng bằng chứng nhận vinh danh của người chiến thắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 40. E2E-WINNER-0040 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0040 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` [E2E-WINNER-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Hiển thị trên `/announcements` (bộ lọc `WINNERS`, `SpotlightBar.latestWinner`) và mở đúng `AnnouncementCitationModal` qua deep-link `#dispatch-{announcementId}` (Truy cập `/announcements#dispatch-{newId}`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Truy cập `/announcements#dispatch-{newId}` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `SpotlightBar` tăng `honoreesCount` +1; deep-link hash tự mở đúng bằng chứng nhận vinh danh của người chiến thắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 41. E2E-WINNER-0041 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0041 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) (Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `CreateAsync` tự đóng cuộc thi nếu còn mở (`contestToClose.IsActive = false`), lưu thông báo và ghi Outbox `contest.announced`. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 42. E2E-WINNER-0042 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0042 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) (Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`)' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `CreateAsync` tự đóng cuộc thi nếu còn mở (`contestToClose.IsActive = false`), lưu thông báo và ghi Outbox `contest.announced`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 43. E2E-WINNER-0043 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0043 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) (Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`)': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `CreateAsync` tự đóng cuộc thi nếu còn mở (`contestToClose.IsActive = false`), lưu thông báo và ghi Outbox `contest.announced`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 44. E2E-WINNER-0044 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0044 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) (Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email |
| 8 | **Kết quả mong đợi** | Khi 'Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`)' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `CreateAsync` tự đóng cuộc thi nếu còn mở (`contestToClose.IsActive = false`), lưu thông báo và ghi Outbox `contest.announced`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 45. E2E-WINNER-0045 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0045 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) [E2E-WINNER-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Admin chủ động tạo Announcement tùy chỉnh gắn `ContestId` + `WinnerEntryId` từ `/admin?tab=announcements` (`POST /api/announcements` với `SendEmailNotification=true`) (Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Admin nhập tiêu đề vinh danh đặc biệt + bật gửi email |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `CreateAsync` tự đóng cuộc thi nếu còn mở (`contestToClose.IsActive = false`), lưu thông báo và ghi Outbox `contest.announced`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 46. E2E-WINNER-0046 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0046 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` (Tin tức khai giảng lớp học cuối tuần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Tin tức khai giảng lớp học cuối tuần |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Lưu thành công; trên `/announcements` bản tin xuất hiện ở tab `NEWS` (không nằm ở tab `WINNERS`) và không phát nhầm sự kiện winner. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 47. E2E-WINNER-0047 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0047 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` (Tin tức khai giảng lớp học cuối tuần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Tin tức khai giảng lớp học cuối tuần |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Lưu thành công; trên `/announcements` bản tin xuất hiện ở tab `NEWS` (không nằm ở tab `WINNERS`) và không phát nhầm sự kiện winner. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 48. E2E-WINNER-0048 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0048 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` (Tin tức khai giảng lớp học cuối tuần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Tin tức khai giảng lớp học cuối tuần |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Lưu thành công; trên `/announcements` bản tin xuất hiện ở tab `NEWS` (không nằm ở tab `WINNERS`) và không phát nhầm sự kiện winner. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 49. E2E-WINNER-0049 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0049 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` (Tin tức khai giảng lớp học cuối tuần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Tin tức khai giảng lớp học cuối tuần |
| 8 | **Kết quả mong đợi** | Khi 'Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Lưu thành công; trên `/announcements` bản tin xuất hiện ở tab `NEWS` (không nằm ở tab `WINNERS`) và không phát nhầm sự kiện winner. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 50. E2E-WINNER-0050 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0050 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` [E2E-WINNER-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Admin tạo Announcement tin tức chung (`ContestId=null`, `WinnerEntryId=null`) từ `/admin?tab=announcements` (Tin tức khai giảng lớp học cuối tuần) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Tin tức khai giảng lớp học cuối tuần |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Lưu thành công; trên `/announcements` bản tin xuất hiện ở tab `NEWS` (không nằm ở tab `WINNERS`) và không phát nhầm sự kiện winner. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 51. E2E-WINNER-0051 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0051 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại (`ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có)) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); `ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có) |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `ResolveReferencesAsync` trả lỗi validation rõ ràng (`400 Bad Request`), không ghi dữ liệu mâu thuẫn vào DB. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 52. E2E-WINNER-0052 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0052 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại (`ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có)) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); `ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có) |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `ResolveReferencesAsync` trả lỗi validation rõ ràng (`400 Bad Request`), không ghi dữ liệu mâu thuẫn vào DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 53. E2E-WINNER-0053 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0053 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại (`ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có)) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); `ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có) |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `ResolveReferencesAsync` trả lỗi validation rõ ràng (`400 Bad Request`), không ghi dữ liệu mâu thuẫn vào DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 54. E2E-WINNER-0054 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0054 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại (`ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có)) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); `ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có) |
| 8 | **Kết quả mong đợi** | Khi 'Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `ResolveReferencesAsync` trả lỗi validation rõ ràng (`400 Bad Request`), không ghi dữ liệu mâu thuẫn vào DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 55. E2E-WINNER-0055 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0055 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại [E2E-WINNER-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Validation tham chiếu chéo: Chặn tạo Announcement khi `WinnerEntryId` không thuộc về `ContestId` đã chọn hoặc ID không tồn tại (`ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có)) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); `ContestId=3001` nhưng `WinnerEntryId=9999` (của contest khác hoặc không có) |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `ResolveReferencesAsync` trả lỗi validation rõ ràng (`400 Bad Request`), không ghi dữ liệu mâu thuẫn vào DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 56. E2E-WINNER-0056 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0056 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 (Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: 100% bị chặn `401 Unauthorized` hoặc `403 Forbidden`; không có thay đổi trạng thái cuộc thi hay thông báo. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 57. E2E-WINNER-0057 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0057 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 (Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: 100% bị chặn `401 Unauthorized` hoặc `403 Forbidden`; không có thay đổi trạng thái cuộc thi hay thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 58. E2E-WINNER-0058 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0058 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 (Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: 100% bị chặn `401 Unauthorized` hoặc `403 Forbidden`; không có thay đổi trạng thái cuộc thi hay thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 59. E2E-WINNER-0059 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0059 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 (Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF |
| 8 | **Kết quả mong đợi** | Khi 'Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: 100% bị chặn `401 Unauthorized` hoặc `403 Forbidden`; không có thay đổi trạng thái cuộc thi hay thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 60. E2E-WINNER-0060 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0060 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 [E2E-WINNER-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Phân quyền nghiêm ngặt: Guest, MEMBER và CHEF gọi `PUT /api/contests/entries/{id}/winner` hoặc `POST/DELETE /api/announcements` đều bị chặn 401/403 (Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Thử gọi qua Gateway bằng không token, JWT MEMBER và JWT CHEF |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: 100% bị chặn `401 Unauthorized` hoặc `403 Forbidden`; không có thay đổi trạng thái cuộc thi hay thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 61. E2E-WINNER-0061 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0061 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` (DELETE `/api/announcements/105`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); DELETE `/api/announcements/105` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: HTTP 200 OK; bản tin biến mất khỏi trang công khai và bảng quản trị. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 62. E2E-WINNER-0062 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0062 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` (DELETE `/api/announcements/105`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); DELETE `/api/announcements/105` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: HTTP 200 OK; bản tin biến mất khỏi trang công khai và bảng quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 63. E2E-WINNER-0063 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0063 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` (DELETE `/api/announcements/105`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); DELETE `/api/announcements/105` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: HTTP 200 OK; bản tin biến mất khỏi trang công khai và bảng quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 64. E2E-WINNER-0064 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0064 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` (DELETE `/api/announcements/105`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); DELETE `/api/announcements/105` |
| 8 | **Kết quả mong đợi** | Khi 'Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: HTTP 200 OK; bản tin biến mất khỏi trang công khai và bảng quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 65. E2E-WINNER-0065 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0065 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` [E2E-WINNER-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Admin xóa Announcement (`DELETE /api/announcements/{id}`) cập nhật ngay trên `/announcements` và `/admin?tab=announcements` (DELETE `/api/announcements/105`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); DELETE `/api/announcements/105` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: HTTP 200 OK; bản tin biến mất khỏi trang công khai và bảng quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 66. E2E-WINNER-0066 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0066 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` (Giả lập lỗi SQL trước `transaction.CommitAsync`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Giả lập lỗi SQL trước `transaction.CommitAsync` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Cả `entry.IsWinner`, `contest.IsActive`, `Announcements` và `OutboxMessages` đều rollback sạch sẽ; không có cuộc thi bị đóng nửa vời mà thiếu thông báo. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 67. E2E-WINNER-0067 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0067 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` (Giả lập lỗi SQL trước `transaction.CommitAsync`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Giả lập lỗi SQL trước `transaction.CommitAsync` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Cả `entry.IsWinner`, `contest.IsActive`, `Announcements` và `OutboxMessages` đều rollback sạch sẽ; không có cuộc thi bị đóng nửa vời mà thiếu thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 68. E2E-WINNER-0068 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0068 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` (Giả lập lỗi SQL trước `transaction.CommitAsync`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Giả lập lỗi SQL trước `transaction.CommitAsync` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Cả `entry.IsWinner`, `contest.IsActive`, `Announcements` và `OutboxMessages` đều rollback sạch sẽ; không có cuộc thi bị đóng nửa vời mà thiếu thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 69. E2E-WINNER-0069 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0069 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` (Giả lập lỗi SQL trước `transaction.CommitAsync`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Giả lập lỗi SQL trước `transaction.CommitAsync` |
| 8 | **Kết quả mong đợi** | Khi 'Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Cả `entry.IsWinner`, `contest.IsActive`, `Announcements` và `OutboxMessages` đều rollback sạch sẽ; không có cuộc thi bị đóng nửa vời mà thiếu thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 70. E2E-WINNER-0070 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0070 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` [E2E-WINNER-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Rollback nguyên tử khi lỗi DB xảy ra giữa bước đóng Contest và bước lưu Outbox trong `SelectWinnerAsync` (Giả lập lỗi SQL trước `transaction.CommitAsync`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Giả lập lỗi SQL trước `transaction.CommitAsync` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Cả `entry.IsWinner`, `contest.IsActive`, `Announcements` và `OutboxMessages` đều rollback sạch sẽ; không có cuộc thi bị đóng nửa vời mà thiếu thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 71. E2E-WINNER-0071 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0071 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc (Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Trang `/announcements` và `/contests` đã thấy Winner ngay lập tức; ngay khi RabbitMQ chạy lại, `ContestOutboxPublisher` đẩy sự kiện bù và thông báo/email đến tay người thắng cuộc đầy đủ. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 72. E2E-WINNER-0072 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0072 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc (Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Trang `/announcements` và `/contests` đã thấy Winner ngay lập tức; ngay khi RabbitMQ chạy lại, `ContestOutboxPublisher` đẩy sự kiện bù và thông báo/email đến tay người thắng cuộc đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 73. E2E-WINNER-0073 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0073 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc (Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Trang `/announcements` và `/contests` đã thấy Winner ngay lập tức; ngay khi RabbitMQ chạy lại, `ContestOutboxPublisher` đẩy sự kiện bù và thông báo/email đến tay người thắng cuộc đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 74. E2E-WINNER-0074 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0074 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc (Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi 'Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Trang `/announcements` và `/contests` đã thấy Winner ngay lập tức; ngay khi RabbitMQ chạy lại, `ContestOutboxPublisher` đẩy sự kiện bù và thông báo/email đến tay người thắng cuộc đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 75. E2E-WINNER-0075 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0075 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc [E2E-WINNER-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Phục hồi Outbox khi RabbitMQ sập đúng lúc Admin công bố người thắng cuộc (Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Dừng `rabbitmq` -> Admin chọn Winner -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Trang `/announcements` và `/contests` đã thấy Winner ngay lập tức; ngay khi RabbitMQ chạy lại, `ContestOutboxPublisher` đẩy sự kiện bù và thông báo/email đến tay người thắng cuộc đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 76. E2E-WINNER-0076 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0076 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` (SMTP cấu hình rỗng hoặc từ chối kết nối) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); SMTP cấu hình rỗng hoặc từ chối kết nối |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Thông báo in-app và SignalR realtime vẫn đến tay người dùng hoặc cơ chế retry/dead-letter tuân thủ `DeliveryRetryPolicy` mà không làm sập worker. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 77. E2E-WINNER-0077 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0077 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` (SMTP cấu hình rỗng hoặc từ chối kết nối) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); SMTP cấu hình rỗng hoặc từ chối kết nối |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Thông báo in-app và SignalR realtime vẫn đến tay người dùng hoặc cơ chế retry/dead-letter tuân thủ `DeliveryRetryPolicy` mà không làm sập worker. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 78. E2E-WINNER-0078 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0078 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` (SMTP cấu hình rỗng hoặc từ chối kết nối) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); SMTP cấu hình rỗng hoặc từ chối kết nối |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Thông báo in-app và SignalR realtime vẫn đến tay người dùng hoặc cơ chế retry/dead-letter tuân thủ `DeliveryRetryPolicy` mà không làm sập worker. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 79. E2E-WINNER-0079 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0079 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` (SMTP cấu hình rỗng hoặc từ chối kết nối) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); SMTP cấu hình rỗng hoặc từ chối kết nối |
| 8 | **Kết quả mong đợi** | Khi 'Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Thông báo in-app và SignalR realtime vẫn đến tay người dùng hoặc cơ chế retry/dead-letter tuân thủ `DeliveryRetryPolicy` mà không làm sập worker. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 80. E2E-WINNER-0080 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0080 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` [E2E-WINNER-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi SMTP server lỗi/tắt lúc `NotificationEventProcessor` xử lý `contest.announced` (SMTP cấu hình rỗng hoặc từ chối kết nối) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); SMTP cấu hình rỗng hoặc từ chối kết nối |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Thông báo in-app và SignalR realtime vẫn đến tay người dùng hoặc cơ chế retry/dead-letter tuân thủ `DeliveryRetryPolicy` mà không làm sập worker. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 81. E2E-WINNER-0081 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0081 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại (RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent` |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `NotificationService` không chèn bản ghi thông báo trùng lặp vào hộp thư người dùng. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 82. E2E-WINNER-0082 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0082 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại (RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent` |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `NotificationService` không chèn bản ghi thông báo trùng lặp vào hộp thư người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 83. E2E-WINNER-0083 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0083 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại (RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent` |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `NotificationService` không chèn bản ghi thông báo trùng lặp vào hộp thư người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 84. E2E-WINNER-0084 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0084 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại (RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent` |
| 8 | **Kết quả mong đợi** | Khi 'Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `NotificationService` không chèn bản ghi thông báo trùng lặp vào hộp thư người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 85. E2E-WINNER-0085 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0085 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại [E2E-WINNER-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Khử trùng thông báo Winner theo `eventKey` (`contest.announced:{contestId}:{winnerEntryId}:user:{userId}`) khi message được giao lại (RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent`) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); RabbitMQ redeliver cùng payload `ContestWinnerAnnouncedEvent` |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `NotificationService` không chèn bản ghi thông báo trùng lặp vào hộp thư người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 86. E2E-WINNER-0086 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0086 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn (entryId=999999) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); entryId=999999 |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Trả `400/404` `'Contest entry not found.'`; giao diện Admin hiện thông báo lỗi rõ ràng. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 87. E2E-WINNER-0087 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0087 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn (entryId=999999) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); entryId=999999 |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Trả `400/404` `'Contest entry not found.'`; giao diện Admin hiện thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 88. E2E-WINNER-0088 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0088 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn (entryId=999999) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); entryId=999999 |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Trả `400/404` `'Contest entry not found.'`; giao diện Admin hiện thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 89. E2E-WINNER-0089 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0089 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn (entryId=999999) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); entryId=999999 |
| 8 | **Kết quả mong đợi** | Khi 'Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Trả `400/404` `'Contest entry not found.'`; giao diện Admin hiện thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 90. E2E-WINNER-0090 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0090 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn [E2E-WINNER-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Chọn Winner cho bài dự thi không tồn tại (`PUT /api/contests/entries/999999/winner`) trả lỗi an toàn (entryId=999999) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); entryId=999999 |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Trả `400/404` `'Contest entry not found.'`; giao diện Admin hiện thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 91. E2E-WINNER-0091 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0091 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner (Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: `contest-service` kiểm tra trạng thái thực tại thời điểm request (`!contest.IsActive \|\| HasWinner`) và từ chối thao tác muộn, giữ kết quả chung cuộc bất biến. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 92. E2E-WINNER-0092 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0092 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner (Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: `contest-service` kiểm tra trạng thái thực tại thời điểm request (`!contest.IsActive \|\| HasWinner`) và từ chối thao tác muộn, giữ kết quả chung cuộc bất biến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 93. E2E-WINNER-0093 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0093 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner (Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: `contest-service` kiểm tra trạng thái thực tại thời điểm request (`!contest.IsActive \|\| HasWinner`) và từ chối thao tác muộn, giữ kết quả chung cuộc bất biến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 94. E2E-WINNER-0094 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0094 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner (Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit |
| 8 | **Kết quả mong đợi** | Khi 'Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: `contest-service` kiểm tra trạng thái thực tại thời điểm request (`!contest.IsActive \|\| HasWinner`) và từ chối thao tác muộn, giữ kết quả chung cuộc bất biến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 95. E2E-WINNER-0095 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0095 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner [E2E-WINNER-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Chặn nộp thêm bài dự thi hoặc bình chọn thêm ở một tab trình duyệt khác ngay sau khi Admin vừa bấm Select Winner (Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); Tab Member đang mở sẵn `/contests/3001` từ trước -> Admin chốt Winner -> Tab Member bấm Vote/Submit |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: `contest-service` kiểm tra trạng thái thực tại thời điểm request (`!contest.IsActive \|\| HasWinner`) và từ chối thao tác muộn, giữ kết quả chung cuộc bất biến. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 96. E2E-WINNER-0096 — Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0096 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)': Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace).<br>2. Thực hiện kịch bản: Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy (entry.Title chứa payload XSS -> Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Cuộc thi RECIPE · Transaction SQL -> Outbox -> Đa kênh)' (RECIPE contest; full ContestDb -> RabbitMQ -> NotificationDb/UI trace); entry.Title chứa payload XSS -> Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Trên cuộc thi loại RECIPE: Cả `AnnouncementsPage`, `ContestChampionsPodium`, `NotificationDropdown` và live toast đều render dạng text thuần an toàn. Cả Champions Podium (/contests), SpotlightBar (/announcements) và hộp thư người nhận cập nhật đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 97. E2E-WINNER-0097 — Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0097 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối': Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check).<br>2. Thực hiện kịch bản: Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy (entry.Title chứa payload XSS -> Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Biến thể Cuộc thi TIP & Kiểm chứng Đặc quyền ADMIN Tuyệt đối' (TIP contest; strict ADMIN role gate + cross-reference check); entry.Title chứa payload XSS -> Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Áp dụng kịch bản 'Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy' cho cuộc thi loại TIP kèm kiểm chứng phân quyền ADMIN tại Gateway/contest-service: mọi caller không phải ADMIN bị từ chối 401/403, còn luồng chuẩn đảm bảo: Cả `AnnouncementsPage`, `ContestChampionsPodium`, `NotificationDropdown` và live toast đều render dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 98. E2E-WINNER-0098 — Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0098 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)': Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response).<br>2. Thực hiện kịch bản: Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy (entry.Title chứa payload XSS -> Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Bất đồng bộ (RabbitMQ / SMTP Trễ · Outbox Eventual Consistency)' (Broker delay 10s / SMTP sink slow response); entry.Title chứa payload XSS -> Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi broker RabbitMQ hoặc SMTP phản hồi chậm trong lúc chạy 'Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy': transaction SQL trên ContestDb không bị chặn, trạng thái Winner hiển thị ngay và Outbox hội tụ đủ thông báo: Cả `AnnouncementsPage`, `ContestChampionsPodium`, `NotificationDropdown` và live toast đều render dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 99. E2E-WINNER-0099 — Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0099 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo': Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced).<br>2. Thực hiện kịch bản: Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy (entry.Title chứa payload XSS -> Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tính Lũy đẳng Phát lại & Khử trùng eventKey Thông báo' (Duplicate SelectWinner call / RabbitMQ redelivery of contest.announced); entry.Title chứa payload XSS -> Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi 'Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy' gặp yêu cầu gọi lặp hoặc redelivery sự kiện contest.announced: khóa eventKey và kiểm tra WinnerEntryId ngăn tạo bản tin/email nhân đôi, giữ chuẩn: Cả `AnnouncementsPage`, `ContestChampionsPodium`, `NotificationDropdown` và live toast đều render dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |

### 100. E2E-WINNER-0100 — Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-WINNER-0100 |
| 3 | **Tên kiểm thử** | Hành trình Công bố Winner [Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)] — Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy [E2E-WINNER-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E chọn người thắng cuộc & phát thông báo đa kênh ở nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)': Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view).<br>2. Thực hiện kịch bản: Bảo vệ XSS khi bài dự thi thắng cuộc có tiêu đề chứa `<script>alert(1)</script>` được đưa tự động vào nội dung Announcement và thông báo đẩy (entry.Title chứa payload XSS -> Admin bấm Select Winner) qua Gateway :8000.<br>3. Theo dõi ContestDb -> Outbox -> RabbitMQ -> NotificationDb/SignalR/SMTP và UI công khai. |
| 7 | **Dữ liệu để kiểm thử** | branch='Đa Trình duyệt Song song (Admin Desktop + Người dùng Mobile 360x800)' (Admin 1280x800 + Member/Guest Mobile 360x800 live view); entry.Title chứa payload XSS -> Admin bấm Select Winner |
| 8 | **Kết quả mong đợi** | Khi Admin thao tác trên Desktop đồng thời người dùng đang mở Mobile 360x800: Citation Modal và toast vinh danh hiển thị rõ không tràn khung, escape sạch XSS và đạt: Cả `AnnouncementsPage`, `ContestChampionsPodium`, `NotificationDropdown` và live toast đều render dạng text thuần an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: AdminContestsTab/AdminAnnouncementsTab -> Gateway -> AnnouncementApplicationService.SelectWinnerAsync/CreateAsync -> Outbox contest.announced -> NotificationEventProcessor & BackendContestQueue -> /announcements & /contests. |
