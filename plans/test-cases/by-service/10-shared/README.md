# 10-shared — Bộ Test Case Chi Tiết Shared Contracts & RabbitMQ Messaging

Tài liệu này là bộ sổ kiểm thử chi tiết dành riêng cho tầng thư viện dùng chung **`shared/`** (`JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging`), được thiết kế trực tiếp từ toàn bộ mã nguồn `.NET 10 + RabbitMQ.Client` của dự án James Thew Culinary Atelier với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `10-shared`

- [10-shared.xlsx](10-shared.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **5 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [10-shared.csv](10-shared.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **450 test case** nối tiếp (`STT` 1..450) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc chạy tự động.
- **5 tài liệu Markdown đặc tả chi tiết theo từng nhóm thành phần nền tảng:**

| # | Mã nhóm | File chi tiết | Phạm vi chức năng & thành phần kỹ thuật | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `SH-ENVELOPE` | [SH-ENVELOPE.md](SH-ENVELOPE.md) | Tuần tự hóa & Giải tuần tự `IntegrationEventEnvelope<T>`, Legacy Root DTO & 12 Domain Events | **90** | 23 | 60 | 7 |
| 2 | `SH-EVENTID` | [SH-EVENTID.md](SH-EVENTID.md) | Định danh Khử trùng Sự kiện (IntegrationEventSerializer.ResolveEventId) & SHA-256 Fallback | **60** | 10 | 38 | 12 |
| 3 | `SH-OUTBOX` | [SH-OUTBOX.md](SH-OUTBOX.md) | RabbitMQ Connection Helper & Outbox Publisher Base (Publisher Confirms, Batch Drain & Fault Recovery) | **90** | 29 | 52 | 9 |
| 4 | `SH-CONSUMER` | [SH-CONSUMER.md](SH-CONSUMER.md) | Chính sách Retry, Hằng số Định tuyến & RabbitMqTopicConsumerBase (DLX/DLQ, 406 Fallback & Queue-Local Retry) | **100** | 36 | 54 | 10 |
| 5 | `SH-CONTRACT` | [SH-CONTRACT.md](SH-CONTRACT.md) | Kiểm định Khóa JWT, Bộ Lọc 30% Xem Trước, Chia Doanh Thu 10/90 & Ràng buộc Shared DTOs | **110** | 41 | 55 | 14 |
| | **TỔNG** | | **Toàn bộ Service 10 - Shared Contracts & Messaging** | **450** | **139** | **259** | **52** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 5 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các phát hiện Kiểm toán Mã nguồn & Kiến trúc quan trọng từ Senior QA trên `shared/`

1. **Phát hiện Nghiêm trọng về mất `RoutingKey` gốc khi Republish Retry trên `RabbitMqTopicConsumerBase.cs` (dòng 129–133 & 160–178):** Khi lần xử lý đầu tiên thất bại tạm thời, consumer republish bản tin vào default exchange `exchange: string.Empty` với `routingKey: QueueName` (ví dụ `"notification.events"`) để tránh làm các sibling consumers nhận lặp sự kiện. Tuy nhiên theo giao thức AMQP 0-9-1, ở lần giao lại (Attempt 2), RabbitMQ gán `delivery.RoutingKey = QueueName` (`"notification.events"`), và dòng 129 lại truyền thẳng `delivery.RoutingKey` vào `HandleMessageAsync(routingKey, ...)` thay vì khôi phục từ `delivery.BasicProperties?.Type` hay header `x-event-type` (thậm chí nếu Attempt 2 lỗi tiếp, dòng 160 còn ghi đè `headers["x-event-type"] = delivery.RoutingKey`). Nếu lớp con `switch (routingKey)` và bỏ qua khóa lạ, lần retry sẽ bị nuốt và `BasicAck` sai! Nhóm `SH-CONSUMER` có bộ case kiểm toán riêng (`SH-CONSUMER-0064`, `0065`) để xác nhận lỗi này và kiểm chứng bản vá ưu tiên `BasicProperties?.Type ?? delivery.RoutingKey`.
2. **Phân biệt chữ hoa/thường trên `JsonElement.TryGetProperty` trong `IntegrationEventSerializer.Deserialize<T>` (`IntegrationEventEnvelope.cs` dòng 34 & 42):** Dù `JsonOptions` bật `PropertyNameCaseInsensitive = true`, phương thức `JsonElement.TryGetProperty` của `.NET` luôn so khớp **phân biệt hoa-thường**. Hiện mã chỉ kiểm tra đúng `"payload"` và `"Payload"`. Nếu đối tác tích hợp gửi `{"PAYLOAD": {...}}`, cả hai nhánh đều trượt, rơi xuống deserialize từ root JSON và trả về record có các trường bằng `0`/`null` thay vì bóc `PAYLOAD` (`SH-ENVELOPE-0069`, `0070`).
3. **Nhạy cảm định dạng byte thô của `ResolveEventId` khi thiếu `BasicProperties.MessageId` (`IntegrationEventEnvelope.cs` dòng 24–25):** Khi `messageId` null/khoảng trắng, fallback `SHA256.HashData(body)` băm trực tiếp mảng byte thô mà không canonicalize JSON và không `.Trim()` tham số `routingKey`. Mọi Outbox Publisher bắt buộc phải gán `BasicProperties.MessageId` cố định để đảm bảo khử trùng ổn định (`SH-EVENTID-0043`, `0044`, `0046`).
4. **Cơ chế `mandatory: true` + Cắt chuỗi lỗi `[..1000]` + Cửa sổ At-Least-Once trên `RabbitMqOutboxPublisherBase.cs` (dòng 89–116):** Kênh gửi bật `publisherConfirmationTrackingEnabled: true` và `mandatory: true`, nên cả trường hợp broker NACK lẫn routing key không có queue nào bind đều ném lỗi, cắt gọn `ex.Message` tối đa `1000` ký tự trước khi gọi `MarkFailedAsync` và ngắt batch để thử lại sau 5s. Nếu broker đã ACK nhưng `MarkPublishedAsync` gặp lỗi SQL tạm thời, sự kiện sẽ được phát lại ở chu kỳ sau (at-least-once), đòi hỏi consumer dùng `ResolveEventId` + bảng `ProcessedEvents` (`SH-OUTBOX-0053`..`0062`).
5. **Phục hồi hai tầng khi nâng cấp Legacy Queue gặp lỗi `406 PRECONDITION_FAILED` (`RabbitMqTopicConsumerBase.cs` dòng 215–246):** Nếu queue cũ tồn tại chưa có `x-dead-letter-exchange`, consumer thử xóa an toàn với `ifUnused: true, ifEmpty: true` để tạo lại kèm DLX; nếu queue đang chứa message chưa đọc, consumer tự chuyển sang `QueueDeclarePassiveAsync` để tiêu thụ tiếp không mất tin nhắn. Lưu ý: khi chạy ở chế độ passive không có DLX, lệnh `BasicNack(requeue: false)` sẽ hủy poison message thay vì đẩy vào `.dlq` (`SH-CONSUMER-0036`..`0038`).
6. **Chốt bảo vệ 30% nội dung trả phí của `ContentPreviewSanitizer.cs`:** Dù mang tên lịch sử `...ToHalf`, cả hai hàm đều tính đúng **30%** (`Math.Ceiling(count * 0.3)`), bảo vệ dấu phẩy nằm trong ngoặc đơn nguyên liệu bằng regex `,(?![^(]*\))`, và kiểm tra tỷ lệ độ dài câu trong ngưỡng `[0.15, 0.60]` (nếu câu đầu quá dài `> 60%` làm lộ bí quyết trả phí hoặc quá cụt `< 15%`, hàm tự động lùi về cắt theo từ kèm `"..."`) (`SH-CONTRACT-0024`..`0048`).
7. **Bảo toàn từng xu trong `AppConstants.RevenueSplit` & Chống IDOR/PCI trên `BillingDtos`:** `CalculateSplit` kẹp số âm về `0`, làm tròn `AdminShare` (10%) bằng `MidpointRounding.AwayFromZero` rồi tính `ChefShare = safeGross - adminShare` đảm bảo tổng luôn khớp 100% đến từng xu; `CreateSubscriptionCheckoutRequest` cố ý loại bỏ `UserId`/`Email` khỏi request body để chống giả mạo định danh, và `PaymentChargeResultDto` chỉ xuất `CardLast4` (`SH-CONTRACT-0051`..`0110`).

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-shared-case-register.py
```
