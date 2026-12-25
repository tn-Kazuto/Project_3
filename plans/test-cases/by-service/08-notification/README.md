# 08-notification — Bộ Test Case Chi Tiết Service Notification

Tài liệu này là bộ sổ kiểm thử chi tiết dành riêng cho **Notification Service** (`services/notification/`), được thiết kế trực tiếp từ mã nguồn thực tế của dự án James Thew Culinary Atelier với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `08-notification`

- [08-notification.xlsx](08-notification.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **6 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [08-notification.csv](08-notification.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **1.300 test case** nối tiếp (`STT` 1..1300) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc xử lý tự động.
- **6 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Phạm vi chức năng & thành phần kỹ thuật | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `NOT-INBOX` | [NOT-INBOX.md](NOT-INBOX.md) | Hộp thư thông báo cá nhân (Inbox, Summary, Unread Count & Mark Read) | **180** | 57 | 94 | 29 |
| 2 | `NOT-TOKEN` | [NOT-TOKEN.md](NOT-TOKEN.md) | Cấu hình Web Push, Đăng ký/Hủy FCM Device Token & Multicast Dispatcher | **200** | 47 | 108 | 45 |
| 3 | `NOT-ADMIN` | [NOT-ADMIN.md](NOT-ADMIN.md) | Quản trị Push Status, Broadcast đa kênh & Quản lý lịch gửi định kỳ (Admin) | **260** | 72 | 120 | 68 |
| 4 | `NOT-EVENT` | [NOT-EVENT.md](NOT-EVENT.md) | Xử lý Integration Events, Fanout Pub/Sub, RabbitMQ ACK/NACK/DLQ, SMTP & Legacy Import | **360** | 65 | 172 | 123 |
| 5 | `NOT-SCHEDULE` | [NOT-SCHEDULE.md](NOT-SCHEDULE.md) | Background Workers gửi thông báo định kỳ & nhắc hạn VIP 3 ngày | **170** | 29 | 82 | 59 |
| 6 | `NOT-HUB` | [NOT-HUB.md](NOT-HUB.md) | SignalR Hubs (NotificationsHub, ContestLiveHub), JWT Negotiation & /health Readiness | **130** | 32 | 48 | 50 |
| | **TỔNG** | | **Toàn bộ Service 08 - Notification** | **1300** | **302** | **624** | **374** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 6 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các điểm lưu ý & phát hiện Contract từ Senior QA khi đối chiếu mã nguồn

1. **Xác thực JWT không độ trễ (`ClockSkew = TimeSpan.Zero`) và phạm vi `?access_token=`:** `Program.cs` chỉ cho phép lấy JWT từ query string `access_token` khi đường dẫn khớp segment `/hub/notifications`. Gửi `?access_token=` vào REST API `/api/notifications` hay `/hub/notifications-fake` đều phải bị từ chối `401`.
2. **Chống IDOR hộp thư cá nhân ngay cả với Admin:** `MarkAsReadAsync(id, userId)` lọc đồng thời `NotificationId == id && UserId == userId` và trả `404 Not Found` (`"Notification not found."`) đồng nhất cho cả ID không tồn tại lẫn ID của người dùng khác. Ngay cả `ADMIN` cũng không đọc/sửa hộp thư cá nhân của `MEMBER` qua các endpoint hộp thư.
3. **Khác biệt giữa `Platform = null` và `Platform = ""` khi đăng ký FCM token:** `(request.Platform ?? "WEB").Trim().ToUpperInvariant()` khiến `null` mặc định về `"WEB"` (`200 OK`), trong khi chuỗi rỗng `""` hoặc khoảng trắng `"   "` sau khi Trim thành `""` bị từ chối `400 Bad Request`.
4. **Cơ chế kép hủy Device Token khi Logout:** `DELETE /api/notifications/device-tokens` ưu tiên đọc query `?token=...`; chỉ khi query trống/khoảng trắng và `Request.HasJsonContentType()` mới đọc JSON body. Nếu body JSON gãy cú pháp, controller bắt `JsonException` và trả `400` `"Invalid device token request payload."`.
5. **Quy tắc `Webpush.FcmOptions.Link` bắt buộc HTTPS:** `FirebaseAdminMessagingTransport.BuildMessages` chỉ điền `Webpush.FcmOptions.Link` khi link đích phân giải thành `https://` hợp lệ; ở môi trường `http://localhost:3000`, `FcmOptions` giữ `null` (tránh lỗi validate của Firebase Admin SDK) trong khi `Data["targetUrl"]` vẫn truyền đường dẫn điều hướng cho client.
6. **Khác biệt mã HTTP khi không tìm thấy `scheduleId` trên Admin Schedules:** `PATCH .../toggle` và `DELETE .../{id}` trả `404 Not Found`, nhưng `POST .../{id}/run-now` hiện map mọi kết quả `!result.Success` sang `400 Bad Request` (`NotificationsController.cs` dòng 196). Các test case `NOT-ADMIN` ghi nhận chính xác hành vi này kèm ghi chú contract.
7. **Phân giải tệp `Audience = ALL` hợp nhất `DeviceTokens`:** Trong `ResolveAudienceUserIdsAsync`, riêng `ALL` thực hiện `.Union(deviceUserIds)` để thiết bị đã đăng ký push nhưng chưa có dòng `NotificationRecipients` vẫn nhận được broadcast chung, trong khi `VIP` và `FREE` chỉ xét các dòng `Recipients.IsActive == true`.
8. **Điều kiện nhận thông báo vinh danh cuộc thi (`contest.announced`):** Người thắng cuộc nhận thêm thông báo thứ hai `"Grand Champion Honors!"` khi `WinnerUserId` nằm trong `activeSubscriberIds` (hội viên VIP đang còn hạn), còn email chúc mừng `SendContestWinnerAsync` luôn gửi tới `WinnerEmail` kể cả khách vãng lai (`WinnerUserId = null`).
9. **Định tuyến `feedback.submitted` cho Admin không phụ thuộc `IsActive`:** Vì `LegacyNotificationImporter` chỉ bật `IsActive = true` cho `Role == "MEMBER"` có hạn gói > `UtcNow` (nên dòng Admin mặc định `IsActive = false`), `ProcessFeedbackSubmittedAsync` truy vấn theo `Role == "ADMIN"` mà không lọc `IsActive`, đảm bảo Admin luôn nhận thông báo đánh giá/góp ý mới.
10. **Chính sách RabbitMQ DLQ phân loại lỗi:** `RabbitMqNotificationWorker` kiểm tra `exception is JsonException`: tin nhắn sai định dạng JSON bị `BasicNack(requeue: false)` đẩy thẳng sang `jamesthew.notification.dead.queue`, còn lỗi DB/mạng tạm thời được `BasicNack(requeue: true)` và bảo vệ chống ghi trùng nhờ khóa duy nhất `EventKey`.

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-notification-case-register.py
```
