# SH-EVENTID — Định danh Khử trùng Sự kiện (IntegrationEventSerializer.ResolveEventId) & SHA-256 Fallback

- **Service / Thư viện:** `10-shared` — `JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging` (.NET 10)
- **Phạm vi lớp & thành phần:** `IntegrationEventSerializer.ResolveEventId(string? messageId, string routingKey, ReadOnlySpan<byte> body)` trên toàn bộ **11 `MessagingConstants.RoutingKeys`**
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs`, `shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs`
- **Fixture chuẩn:** Ưu tiên `MessageId` tường minh (UUID, khóa số Outbox, cắt khoảng trắng ASCII/Unicode, biên 255 byte AMQP `shortstr`), fallback `SHA256.HashData(body)` (`{routingKey}:{64-UPPER-HEX}`, vector rỗng NIST, nhạy cảm khoảng trắng/thứ tự khóa JSON khi thiếu `MessageId`, NFC/NFD tiếng Việt, binary hỏng, NUL byte và tải 1–10 MiB).
- **Tổng số test case:** **60** (`Critical`: 10 · `Major`: 38 · `Minor`: 12)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `SH-EVENTID-0001` | MessageId dạng UUID v4 chuẩn được giữ nguyên [SH-EVENTID-0001] | Critical | Untested |
| 2 | `SH-EVENTID-0002` | MessageId dạng GUID chữ hoa giữ nguyên kiểu chữ (không tự ý lowercase) [SH-EVENTID-0002] | Major | Untested |
| 3 | `SH-EVENTID-0003` | MessageId là khóa số nguyên Outbox (`"1042"`) trả về đúng chuỗi số [SH-EVENTID-0003] | Major | Untested |
| 4 | `SH-EVENTID-0004` | MessageId định danh nghiệp vụ ghép dấu hai chấm (`"billing:sub:42:v1"`) [SH-EVENTID-0004] | Major | Untested |
| 5 | `SH-EVENTID-0005` | MessageId có khoảng trắng ở đầu (`"   msg-qa-005"`) được `Trim()` sạch [SH-EVENTID-0005] | Major | Untested |
| 6 | `SH-EVENTID-0006` | MessageId có khoảng trắng ở cuối (`"msg-qa-006   "`) được `Trim()` sạch [SH-EVENTID-0006] | Major | Untested |
| 7 | `SH-EVENTID-0007` | MessageId bao quanh bởi tab và CRLF (`"\t\r\n  msg-qa-007 \n\t"`) được cắt gọn [SH-EVENTID-0007] | Major | Untested |
| 8 | `SH-EVENTID-0008` | MessageId bao quanh bởi khoảng trắng Unicode NBSP (`\u00A0`) được `.Trim()` loại bỏ [SH-EVENTID-0008] | Minor | Untested |
| 9 | `SH-EVENTID-0009` | MessageId chứa khoảng trắng ở giữa (`"msg qa 009"`) bảo toàn khoảng trắng nội bộ [SH-EVENTID-0009] | Minor | Untested |
| 10 | `SH-EVENTID-0010` | MessageId dài đúng 1 ký tự (`"0"`) không bị nhầm là rỗng [SH-EVENTID-0010] | Major | Untested |
| 11 | `SH-EVENTID-0011` | Kiểm toán biên độ dài MessageId 255 ký tự (giới hạn AMQP `shortstr`) đối chiếu cột SQL `ProcessedEvents` [SH-EVENTID-0011] | Major | Untested |
| 12 | `SH-EVENTID-0012` | MessageId tường minh bất biến ngay cả khi body JSON thay đổi format khoảng trắng [SH-EVENTID-0012] | Critical | Untested |
| 13 | `SH-EVENTID-0013` | MessageId tường minh ưu tiên tuyệt đối ngay cả khi `routingKey` thay đổi khi republish retry [SH-EVENTID-0013] | Critical | Untested |
| 14 | `SH-EVENTID-0014` | MessageId tường minh hoạt động bình thường khi `body` là `ReadOnlySpan<byte>.Empty` [SH-EVENTID-0014] | Major | Untested |
| 15 | `SH-EVENTID-0015` | MessageId tường minh hoạt động bình thường khi `routingKey` là chuỗi rỗng `""` [SH-EVENTID-0015] | Minor | Untested |
| 16 | `SH-EVENTID-0016` | Định dạng MessageId thực tế từ `BillingOutboxPublisher` (`Guid.ToString("N")` 32 ký tự hex) [SH-EVENTID-0016] | Major | Untested |
| 17 | `SH-EVENTID-0017` | Định dạng MessageId thực tế từ `CatalogOutboxPublisher` (`Guid.ToString("D")` 36 ký tự) [SH-EVENTID-0017] | Major | Untested |
| 18 | `SH-EVENTID-0018` | Định dạng MessageId thực tế từ `ContestOutboxPublisher` [SH-EVENTID-0018] | Major | Untested |
| 19 | `SH-EVENTID-0019` | Định dạng MessageId thực tế từ `CommunityOutboxPublisher` [SH-EVENTID-0019] | Major | Untested |
| 20 | `SH-EVENTID-0020` | Định dạng MessageId thực tế từ `MediaOutboxPublisher` gắn `TicketId` [SH-EVENTID-0020] | Major | Untested |
| 21 | `SH-EVENTID-0021` | Fallback SHA-256 khi `messageId = null` [SH-EVENTID-0021] | Critical | Untested |
| 22 | `SH-EVENTID-0022` | Fallback SHA-256 khi `messageId = ""` (chuỗi rỗng) cho kết quả giống hệt `null` [SH-EVENTID-0022] | Critical | Untested |
| 23 | `SH-EVENTID-0023` | Fallback SHA-256 khi `messageId = "    "` (chỉ khoảng trắng) không bao giờ trả về khóa rỗng [SH-EVENTID-0023] | Critical | Untested |
| 24 | `SH-EVENTID-0024` | Fallback SHA-256 khi `messageId = "\t\r\n"` (ký tự điều khiển trắng) [SH-EVENTID-0024] | Major | Untested |
| 25 | `SH-EVENTID-0025` | Fallback SHA-256 khi `messageId = "\u00A0\u2003"` (khoảng trắng Unicode NBSP/EmSpace) [SH-EVENTID-0025] | Major | Untested |
| 26 | `SH-EVENTID-0026` | Vector chuẩn NIST SHA-256 khi `messageId = null` và `body` rỗng (`ReadOnlySpan<byte>.Empty`) [SH-EVENTID-0026] | Major | Untested |
| 27 | `SH-EVENTID-0027` | Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.activated` [SH-EVENTID-0027] | Major | Untested |
| 28 | `SH-EVENTID-0028` | Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.expired` [SH-EVENTID-0028] | Major | Untested |
| 29 | `SH-EVENTID-0029` | Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.published` [SH-EVENTID-0029] | Major | Untested |
| 30 | `SH-EVENTID-0030` | Sinh khóa fallback SHA-256 chuẩn cho routing key `tip.published` [SH-EVENTID-0030] | Major | Untested |
| 31 | `SH-EVENTID-0031` | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.created` [SH-EVENTID-0031] | Major | Untested |
| 32 | `SH-EVENTID-0032` | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.announced` [SH-EVENTID-0032] | Major | Untested |
| 33 | `SH-EVENTID-0033` | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.vote.casted` [SH-EVENTID-0033] | Major | Untested |
| 34 | `SH-EVENTID-0034` | Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.submitted` [SH-EVENTID-0034] | Major | Untested |
| 35 | `SH-EVENTID-0035` | Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.deleted` [SH-EVENTID-0035] | Major | Untested |
| 36 | `SH-EVENTID-0036` | Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.shared` [SH-EVENTID-0036] | Major | Untested |
| 37 | `SH-EVENTID-0037` | Sinh khóa fallback SHA-256 chuẩn cho routing key `media.uploaded` [SH-EVENTID-0037] | Major | Untested |
| 38 | `SH-EVENTID-0038` | Tính tất định tuyệt đối qua 1.000 lần gọi lặp lại trên cùng span byte UTF-8 [SH-EVENTID-0038] | Critical | Untested |
| 39 | `SH-EVENTID-0039` | Định dạng thập lục phân viết hoa toàn bộ (`Convert.ToHexString`) tránh lệch collation SQL [SH-EVENTID-0039] | Major | Untested |
| 40 | `SH-EVENTID-0040` | Hiệu ứng thác đổ SHA-256 khi thay đổi đúng 1 bit / 1 ký tự trong JSON body (`501` -> `502`) [SH-EVENTID-0040] | Critical | Untested |
| 41 | `SH-EVENTID-0041` | Cách ly không gian tên theo `routingKey` khi hai sự kiện khác loại có cùng chuỗi byte JSON [SH-EVENTID-0041] | Major | Untested |
| 42 | `SH-EVENTID-0042` | Cô lập lát cắt bộ nhớ `buffer.AsSpan(offset, length)` khi tính SHA-256 fallback [SH-EVENTID-0042] | Major | Untested |
| 43 | `SH-EVENTID-0043` | Kiểm toán Senior QA: Nhạy cảm khoảng trắng JSON khi thiếu `MessageId` (`{"a":1}` vs `{ "a": 1 }`) [SH-EVENTID-0043] | Critical | Untested |
| 44 | `SH-EVENTID-0044` | Kiểm toán Senior QA: Nhạy cảm thứ tự khóa JSON khi thiếu `MessageId` (`{"a":1,"b":2}` vs `{"b":2,"a":1}`) [SH-EVENTID-0044] | Major | Untested |
| 45 | `SH-EVENTID-0045` | Khác biệt chuẩn hóa Unicode NFC vs NFD tiếng Việt (`"Phở"` dựng sẵn vs tổ hợp) trên SHA-256 fallback [SH-EVENTID-0045] | Minor | Untested |
| 46 | `SH-EVENTID-0046` | Kiểm toán Senior QA: `routingKey` có khoảng trắng thừa (`" recipe.published "`) không được `Trim()` ở nhánh fallback [SH-EVENTID-0046] | Minor | Untested |
| 47 | `SH-EVENTID-0047` | Không ném lỗi khi `routingKey` rỗng `""` và `messageId = null` [SH-EVENTID-0047] | Major | Untested |
| 48 | `SH-EVENTID-0048` | Xử lý `routingKey` chứa nhiều dấu hai chấm (`"atelier:vip:recipe"`) [SH-EVENTID-0048] | Minor | Untested |
| 49 | `SH-EVENTID-0049` | Phân biệt chữ hoa/thường trong `routingKey` (`"Recipe.Published"` vs `"recipe.published"`) [SH-EVENTID-0049] | Minor | Untested |
| 50 | `SH-EVENTID-0050` | Băm chính xác payload chứa cặp surrogate UTF-8 4-byte (emoji đầu bếp `👨‍🍳🔥🍜`) [SH-EVENTID-0050] | Minor | Untested |
| 51 | `SH-EVENTID-0051` | An toàn tuyệt đối với payload nhị phân hỏng phi-UTF8 (`0x00, 0xFF, 0x80, 0x7F`) khi ghi log poison message [SH-EVENTID-0051] | Major | Untested |
| 52 | `SH-EVENTID-0052` | Không bị cắt cụt kiểu C-string khi giữa mảng byte có byte NUL (`0x00`) [SH-EVENTID-0052] | Major | Untested |
| 53 | `SH-EVENTID-0053` | Hiệu năng zero-copy với payload lớn 1 MiB (`1.048.576` bytes) qua `ReadOnlySpan<byte>` [SH-EVENTID-0053] | Minor | Untested |
| 54 | `SH-EVENTID-0054` | Kiểm thử chịu tải payload cực lớn 10 MiB không tràn bộ nhớ stack [SH-EVENTID-0054] | Minor | Untested |
| 55 | `SH-EVENTID-0055` | An toàn chuỗi khi `messageId` chứa payload SQL Injection sentinel (`"id'; DROP TABLE ProcessedEvents;--"`) [SH-EVENTID-0055] | Major | Untested |
| 56 | `SH-EVENTID-0056` | Xử lý `messageId` có ký tự xuống dòng nội bộ (`"id-1\nid-2"`) phục vụ kiểm toán chống Log Forging [SH-EVENTID-0056] | Minor | Untested |
| 57 | `SH-EVENTID-0057` | Biên `messageId` chỉ có 1 ký tự hợp lệ nằm giữa 500 khoảng trắng hai bên [SH-EVENTID-0057] | Minor | Untested |
| 58 | `SH-EVENTID-0058` | Tương thích trực tiếp với `ReadOnlyMemory<byte>.Span` từ `BasicDeliverEventArgs.Body` của RabbitMQ.Client 7.x [SH-EVENTID-0058] | Major | Untested |
| 59 | `SH-EVENTID-0059` | An toàn đa luồng khi 64 luồng gọi `ResolveEventId` đồng thời trên cùng vùng nhớ và vùng nhớ riêng [SH-EVENTID-0059] | Major | Untested |
| 60 | `SH-EVENTID-0060` | Chuỗi liên kết hợp đồng đầu-cuối: `RabbitMqOutboxPublisherBase` phát `MessageId` -> Consumer `ResolveEventId` khôi phục đúng khóa [SH-EVENTID-0060] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. SH-EVENTID-0001 — MessageId dạng UUID v4 chuẩn được giữ nguyên [SH-EVENTID-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0001 |
| 3 | **Tên kiểm thử** | MessageId dạng UUID v4 chuẩn được giữ nguyên [SH-EVENTID-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '550e8400-e29b-41d4-a716-446655440000'`, `routingKey = 'recipe.published'` và byte UTF-8 của body `{"recipeId":501}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='550e8400-e29b-41d4-a716-446655440000'; routingKey='recipe.published'; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"550e8400-e29b-41d4-a716-446655440000"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. SH-EVENTID-0002 — MessageId dạng GUID chữ hoa giữ nguyên kiểu chữ (không tự ý lowercase) [SH-EVENTID-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0002 |
| 3 | **Tên kiểm thử** | MessageId dạng GUID chữ hoa giữ nguyên kiểu chữ (không tự ý lowercase) [SH-EVENTID-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'A1B2C3D4-E5F6-4789-8ABC-DEF012345678'`, `routingKey = 'tip.published'` và byte UTF-8 của body `{"tipId":801}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='A1B2C3D4-E5F6-4789-8ABC-DEF012345678'; routingKey='tip.published'; body={"tipId":801} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"A1B2C3D4-E5F6-4789-8ABC-DEF012345678"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. SH-EVENTID-0003 — MessageId là khóa số nguyên Outbox (`"1042"`) trả về đúng chuỗi số [SH-EVENTID-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0003 |
| 3 | **Tên kiểm thử** | MessageId là khóa số nguyên Outbox (`"1042"`) trả về đúng chuỗi số [SH-EVENTID-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '1042'`, `routingKey = 'subscription.activated'` và byte UTF-8 của body `{"userId":42}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='1042'; routingKey='subscription.activated'; body={"userId":42} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"1042"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. SH-EVENTID-0004 — MessageId định danh nghiệp vụ ghép dấu hai chấm (`"billing:sub:42:v1"`) [SH-EVENTID-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0004 |
| 3 | **Tên kiểm thử** | MessageId định danh nghiệp vụ ghép dấu hai chấm (`"billing:sub:42:v1"`) [SH-EVENTID-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'billing:sub:42:v1'`, `routingKey = 'subscription.activated'` và byte UTF-8 của body `{"userId":42}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='billing:sub:42:v1'; routingKey='subscription.activated'; body={"userId":42} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"billing:sub:42:v1"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. SH-EVENTID-0005 — MessageId có khoảng trắng ở đầu (`"   msg-qa-005"`) được `Trim()` sạch [SH-EVENTID-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0005 |
| 3 | **Tên kiểm thử** | MessageId có khoảng trắng ở đầu (`"   msg-qa-005"`) được `Trim()` sạch [SH-EVENTID-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '   msg-qa-005'`, `routingKey = 'contest.created'` và byte UTF-8 của body `{"contestId":3001}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='   msg-qa-005'; routingKey='contest.created'; body={"contestId":3001} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"msg-qa-005"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. SH-EVENTID-0006 — MessageId có khoảng trắng ở cuối (`"msg-qa-006   "`) được `Trim()` sạch [SH-EVENTID-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0006 |
| 3 | **Tên kiểm thử** | MessageId có khoảng trắng ở cuối (`"msg-qa-006   "`) được `Trim()` sạch [SH-EVENTID-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'msg-qa-006   '`, `routingKey = 'contest.announced'` và byte UTF-8 của body `{"contestId":3001}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='msg-qa-006   '; routingKey='contest.announced'; body={"contestId":3001} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"msg-qa-006"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. SH-EVENTID-0007 — MessageId bao quanh bởi tab và CRLF (`"\t\r\n  msg-qa-007 \n\t"`) được cắt gọn [SH-EVENTID-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0007 |
| 3 | **Tên kiểm thử** | MessageId bao quanh bởi tab và CRLF (`"\t\r\n  msg-qa-007 \n\t"`) được cắt gọn [SH-EVENTID-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '\t\r\n  msg-qa-007 \n\t'`, `routingKey = 'feedback.submitted'` và byte UTF-8 của body `{"feedbackId":701}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='\t\r\n  msg-qa-007 \n\t'; routingKey='feedback.submitted'; body={"feedbackId":701} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"msg-qa-007"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. SH-EVENTID-0008 — MessageId bao quanh bởi khoảng trắng Unicode NBSP (`\u00A0`) được `.Trim()` loại bỏ [SH-EVENTID-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0008 |
| 3 | **Tên kiểm thử** | MessageId bao quanh bởi khoảng trắng Unicode NBSP (`\u00A0`) được `.Trim()` loại bỏ [SH-EVENTID-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '\xa0msg-qa-008\xa0'`, `routingKey = 'recipe.shared'` và byte UTF-8 của body `{"recipeId":501}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='\xa0msg-qa-008\xa0'; routingKey='recipe.shared'; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"msg-qa-008"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. SH-EVENTID-0009 — MessageId chứa khoảng trắng ở giữa (`"msg qa 009"`) bảo toàn khoảng trắng nội bộ [SH-EVENTID-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0009 |
| 3 | **Tên kiểm thử** | MessageId chứa khoảng trắng ở giữa (`"msg qa 009"`) bảo toàn khoảng trắng nội bộ [SH-EVENTID-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '  msg qa 009  '`, `routingKey = 'media.uploaded'` và byte UTF-8 của body `{"userId":1}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='  msg qa 009  '; routingKey='media.uploaded'; body={"userId":1} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"msg qa 009"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. SH-EVENTID-0010 — MessageId dài đúng 1 ký tự (`"0"`) không bị nhầm là rỗng [SH-EVENTID-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0010 |
| 3 | **Tên kiểm thử** | MessageId dài đúng 1 ký tự (`"0"`) không bị nhầm là rỗng [SH-EVENTID-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '0'`, `routingKey = 'feedback.deleted'` và byte UTF-8 của body `{"feedbackId":1}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='0'; routingKey='feedback.deleted'; body={"feedbackId":1} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"0"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. SH-EVENTID-0011 — Kiểm toán biên độ dài MessageId 255 ký tự (giới hạn AMQP `shortstr`) đối chiếu cột SQL `ProcessedEvents` [SH-EVENTID-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0011 |
| 3 | **Tên kiểm thử** | Kiểm toán biên độ dài MessageId 255 ký tự (giới hạn AMQP `shortstr`) đối chiếu cột SQL `ProcessedEvents` [SH-EVENTID-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'MMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMM'`, `routingKey = 'recipe.published'` và byte UTF-8 của body `{"recipeId":501}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='MMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMM'; routingKey='recipe.published'; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"MMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMM"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Lưu ý Senior QA: Nếu bảng `ProcessedEvents.EventId` của consumer giới hạn `MaxLength(128)` hoặc `MaxLength(200)`, cần đảm bảo producer dùng GUID <= 64 ký tự. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. SH-EVENTID-0012 — MessageId tường minh bất biến ngay cả khi body JSON thay đổi format khoảng trắng [SH-EVENTID-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0012 |
| 3 | **Tên kiểm thử** | MessageId tường minh bất biến ngay cả khi body JSON thay đổi format khoảng trắng [SH-EVENTID-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'evt-fixed-012'`, `routingKey = 'recipe.published'` và byte UTF-8 của body `Call 1: {"recipeId":501} vs Call 2: { "recipeId": 501 }`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='evt-fixed-012'; routingKey='recipe.published'; body=Call 1: {"recipeId":501} vs Call 2: { "recipeId": 501 } |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"evt-fixed-012"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. SH-EVENTID-0013 — MessageId tường minh ưu tiên tuyệt đối ngay cả khi `routingKey` thay đổi khi republish retry [SH-EVENTID-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0013 |
| 3 | **Tên kiểm thử** | MessageId tường minh ưu tiên tuyệt đối ngay cả khi `routingKey` thay đổi khi republish retry [SH-EVENTID-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'evt-fixed-013'`, `routingKey = 'Call 1: recipe.published vs Call 2: notification.events'` và byte UTF-8 của body `{"recipeId":501}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='evt-fixed-013'; routingKey='Call 1: recipe.published vs Call 2: notification.events'; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"evt-fixed-013"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Nhờ ưu tiên `MessageId` trước `routingKey`, idempotency vẫn giữ đúng khóa ngay cả khi retry republish qua default exchange làm đổi `delivery.RoutingKey` sang `QueueName`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. SH-EVENTID-0014 — MessageId tường minh hoạt động bình thường khi `body` là `ReadOnlySpan<byte>.Empty` [SH-EVENTID-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0014 |
| 3 | **Tên kiểm thử** | MessageId tường minh hoạt động bình thường khi `body` là `ReadOnlySpan<byte>.Empty` [SH-EVENTID-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'evt-empty-body-014'`, `routingKey = 'tip.published'` và byte UTF-8 của body `<empty byte[0]>`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='evt-empty-body-014'; routingKey='tip.published'; body=<empty byte[0]> |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"evt-empty-body-014"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. SH-EVENTID-0015 — MessageId tường minh hoạt động bình thường khi `routingKey` là chuỗi rỗng `""` [SH-EVENTID-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0015 |
| 3 | **Tên kiểm thử** | MessageId tường minh hoạt động bình thường khi `routingKey` là chuỗi rỗng `""` [SH-EVENTID-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'evt-empty-rk-015'`, `routingKey = ''` và byte UTF-8 của body `{"tipId":1}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='evt-empty-rk-015'; routingKey=''; body={"tipId":1} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"evt-empty-rk-015"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. SH-EVENTID-0016 — Định dạng MessageId thực tế từ `BillingOutboxPublisher` (`Guid.ToString("N")` 32 ký tự hex) [SH-EVENTID-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0016 |
| 3 | **Tên kiểm thử** | Định dạng MessageId thực tế từ `BillingOutboxPublisher` (`Guid.ToString("N")` 32 ký tự hex) [SH-EVENTID-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '9f8e7d6c5b4a432189ab0123456789cd'`, `routingKey = 'subscription.activated'` và byte UTF-8 của body `{"userId":42}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='9f8e7d6c5b4a432189ab0123456789cd'; routingKey='subscription.activated'; body={"userId":42} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"9f8e7d6c5b4a432189ab0123456789cd"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. SH-EVENTID-0017 — Định dạng MessageId thực tế từ `CatalogOutboxPublisher` (`Guid.ToString("D")` 36 ký tự) [SH-EVENTID-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0017 |
| 3 | **Tên kiểm thử** | Định dạng MessageId thực tế từ `CatalogOutboxPublisher` (`Guid.ToString("D")` 36 ký tự) [SH-EVENTID-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '12345678-90ab-4cde-8f01-234567890abc'`, `routingKey = 'recipe.published'` và byte UTF-8 của body `{"recipeId":501}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='12345678-90ab-4cde-8f01-234567890abc'; routingKey='recipe.published'; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"12345678-90ab-4cde-8f01-234567890abc"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. SH-EVENTID-0018 — Định dạng MessageId thực tế từ `ContestOutboxPublisher` [SH-EVENTID-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0018 |
| 3 | **Tên kiểm thử** | Định dạng MessageId thực tế từ `ContestOutboxPublisher` [SH-EVENTID-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'contest-outbox-3001-winner'`, `routingKey = 'contest.announced'` và byte UTF-8 của body `{"contestId":3001}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='contest-outbox-3001-winner'; routingKey='contest.announced'; body={"contestId":3001} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"contest-outbox-3001-winner"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. SH-EVENTID-0019 — Định dạng MessageId thực tế từ `CommunityOutboxPublisher` [SH-EVENTID-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0019 |
| 3 | **Tên kiểm thử** | Định dạng MessageId thực tế từ `CommunityOutboxPublisher` [SH-EVENTID-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'community-outbox-fb-701'`, `routingKey = 'feedback.submitted'` và byte UTF-8 của body `{"feedbackId":701}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='community-outbox-fb-701'; routingKey='feedback.submitted'; body={"feedbackId":701} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"community-outbox-fb-701"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. SH-EVENTID-0020 — Định dạng MessageId thực tế từ `MediaOutboxPublisher` gắn `TicketId` [SH-EVENTID-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0020 |
| 3 | **Tên kiểm thử** | Định dạng MessageId thực tế từ `MediaOutboxPublisher` gắn `TicketId` [SH-EVENTID-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `if (!string.IsNullOrWhiteSpace(messageId)) return messageId.Trim();` trong `IntegrationEventSerializer.ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = 'media-ticket-aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee'`, `routingKey = 'media.uploaded'` và byte UTF-8 của body `{"userId":42}`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, bodySpan)`. 3) Đối chiếu giá trị chuỗi trả về và xác nhận không sinh hậu tố băm `:SHA256`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='media-ticket-aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee'; routingKey='media.uploaded'; body={"userId":42} |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"media-ticket-aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. SH-EVENTID-0021 — Fallback SHA-256 khi `messageId = null` [SH-EVENTID-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0021 |
| 3 | **Tên kiểm thử** | Fallback SHA-256 khi `messageId = null` [SH-EVENTID-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh mọi biến thể `messageId` null hoặc toàn khoảng trắng đều đi vào nhánh tính `SHA256.HashData(body)` và trả về `{routingKey}:{64-HEX}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = None`, `routingKey = "recipe.published"`, `body = Encoding.UTF8.GetBytes('{"recipeId":501}')`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body)`. 3) Kiểm tra cấu trúc tiền tố `recipe.published:` và 64 ký tự hex in hoa giống hệt trường hợp `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | messageId=None; routingKey="recipe.published"; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chuỗi định dạng `recipe.published:<64 ký tự HEX A-F0-9>`, trùng khớp 100% với kết quả khi `messageId = null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. SH-EVENTID-0022 — Fallback SHA-256 khi `messageId = ""` (chuỗi rỗng) cho kết quả giống hệt `null` [SH-EVENTID-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0022 |
| 3 | **Tên kiểm thử** | Fallback SHA-256 khi `messageId = ""` (chuỗi rỗng) cho kết quả giống hệt `null` [SH-EVENTID-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh mọi biến thể `messageId` null hoặc toàn khoảng trắng đều đi vào nhánh tính `SHA256.HashData(body)` và trả về `{routingKey}:{64-HEX}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = ''`, `routingKey = "recipe.published"`, `body = Encoding.UTF8.GetBytes('{"recipeId":501}')`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body)`. 3) Kiểm tra cấu trúc tiền tố `recipe.published:` và 64 ký tự hex in hoa giống hệt trường hợp `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | messageId=''; routingKey="recipe.published"; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chuỗi định dạng `recipe.published:<64 ký tự HEX A-F0-9>`, trùng khớp 100% với kết quả khi `messageId = null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. SH-EVENTID-0023 — Fallback SHA-256 khi `messageId = "    "` (chỉ khoảng trắng) không bao giờ trả về khóa rỗng [SH-EVENTID-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0023 |
| 3 | **Tên kiểm thử** | Fallback SHA-256 khi `messageId = "    "` (chỉ khoảng trắng) không bao giờ trả về khóa rỗng [SH-EVENTID-0023] |
| 4 | **Mô tả kiểm thử** | Xác minh mọi biến thể `messageId` null hoặc toàn khoảng trắng đều đi vào nhánh tính `SHA256.HashData(body)` và trả về `{routingKey}:{64-HEX}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '    '`, `routingKey = "recipe.published"`, `body = Encoding.UTF8.GetBytes('{"recipeId":501}')`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body)`. 3) Kiểm tra cấu trúc tiền tố `recipe.published:` và 64 ký tự hex in hoa giống hệt trường hợp `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='    '; routingKey="recipe.published"; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chuỗi định dạng `recipe.published:<64 ký tự HEX A-F0-9>`, trùng khớp 100% với kết quả khi `messageId = null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. SH-EVENTID-0024 — Fallback SHA-256 khi `messageId = "\t\r\n"` (ký tự điều khiển trắng) [SH-EVENTID-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0024 |
| 3 | **Tên kiểm thử** | Fallback SHA-256 khi `messageId = "\t\r\n"` (ký tự điều khiển trắng) [SH-EVENTID-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh mọi biến thể `messageId` null hoặc toàn khoảng trắng đều đi vào nhánh tính `SHA256.HashData(body)` và trả về `{routingKey}:{64-HEX}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '\t\r\n'`, `routingKey = "recipe.published"`, `body = Encoding.UTF8.GetBytes('{"recipeId":501}')`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body)`. 3) Kiểm tra cấu trúc tiền tố `recipe.published:` và 64 ký tự hex in hoa giống hệt trường hợp `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='\t\r\n'; routingKey="recipe.published"; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chuỗi định dạng `recipe.published:<64 ký tự HEX A-F0-9>`, trùng khớp 100% với kết quả khi `messageId = null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. SH-EVENTID-0025 — Fallback SHA-256 khi `messageId = "\u00A0\u2003"` (khoảng trắng Unicode NBSP/EmSpace) [SH-EVENTID-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0025 |
| 3 | **Tên kiểm thử** | Fallback SHA-256 khi `messageId = "\u00A0\u2003"` (khoảng trắng Unicode NBSP/EmSpace) [SH-EVENTID-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh mọi biến thể `messageId` null hoặc toàn khoảng trắng đều đi vào nhánh tính `SHA256.HashData(body)` và trả về `{routingKey}:{64-HEX}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị `messageId = '\xa0\u2003'`, `routingKey = "recipe.published"`, `body = Encoding.UTF8.GetBytes('{"recipeId":501}')`. 2) Gọi `IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body)`. 3) Kiểm tra cấu trúc tiền tố `recipe.published:` và 64 ký tự hex in hoa giống hệt trường hợp `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | messageId='\xa0\u2003'; routingKey="recipe.published"; body={"recipeId":501} |
| 8 | **Kết quả mong đợi** | Trả về chuỗi định dạng `recipe.published:<64 ký tự HEX A-F0-9>`, trùng khớp 100% với kết quả khi `messageId = null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. SH-EVENTID-0026 — Vector chuẩn NIST SHA-256 khi `messageId = null` và `body` rỗng (`ReadOnlySpan<byte>.Empty`) [SH-EVENTID-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0026 |
| 3 | **Tên kiểm thử** | Vector chuẩn NIST SHA-256 khi `messageId = null` và `body` rỗng (`ReadOnlySpan<byte>.Empty`) [SH-EVENTID-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng giá trị băm SHA-256 rỗng chuẩn quốc tế `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `IntegrationEventSerializer.ResolveEventId(null, "tip.published", ReadOnlySpan<byte>.Empty)`. 2) So sánh chuỗi kết quả với hằng vector SHA-256 của chuỗi rỗng. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey='tip.published'; body=byte[0] |
| 8 | **Kết quả mong đợi** | Trả về chính xác `"tip.published:E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. SH-EVENTID-0027 — Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.activated` [SH-EVENTID-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0027 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.activated` [SH-EVENTID-0027] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "subscription.activated", body)` tạo định danh tất định có độ dài `87` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"userId":42,"planType":"MONTHLY"}` và gọi `ResolveEventId(null, "subscription.activated", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"subscription.activated:"`, tổng độ dài `87` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="subscription.activated"; body={"userId":42,"planType":"MONTHLY"} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `87` ký tự bắt đầu bằng `"subscription.activated:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. SH-EVENTID-0028 — Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.expired` [SH-EVENTID-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0028 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `subscription.expired` [SH-EVENTID-0028] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "subscription.expired", body)` tạo định danh tất định có độ dài `85` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"userId":42,"expiredAt":"2026-08-01T00:00:00Z"}` và gọi `ResolveEventId(null, "subscription.expired", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"subscription.expired:"`, tổng độ dài `85` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="subscription.expired"; body={"userId":42,"expiredAt":"2026-08-01T00:00:00Z"} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `85` ký tự bắt đầu bằng `"subscription.expired:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. SH-EVENTID-0029 — Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.published` [SH-EVENTID-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0029 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.published` [SH-EVENTID-0029] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "recipe.published", body)` tạo định danh tất định có độ dài `81` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"recipeId":501,"isFree":false}` và gọi `ResolveEventId(null, "recipe.published", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"recipe.published:"`, tổng độ dài `81` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="recipe.published"; body={"recipeId":501,"isFree":false} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `81` ký tự bắt đầu bằng `"recipe.published:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. SH-EVENTID-0030 — Sinh khóa fallback SHA-256 chuẩn cho routing key `tip.published` [SH-EVENTID-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0030 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `tip.published` [SH-EVENTID-0030] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "tip.published", body)` tạo định danh tất định có độ dài `78` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"tipId":801,"isFree":true}` và gọi `ResolveEventId(null, "tip.published", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"tip.published:"`, tổng độ dài `78` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="tip.published"; body={"tipId":801,"isFree":true} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `78` ký tự bắt đầu bằng `"tip.published:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. SH-EVENTID-0031 — Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.created` [SH-EVENTID-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0031 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.created` [SH-EVENTID-0031] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "contest.created", body)` tạo định danh tất định có độ dài `80` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"contestId":3001,"contestType":"RECIPE"}` và gọi `ResolveEventId(null, "contest.created", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"contest.created:"`, tổng độ dài `80` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="contest.created"; body={"contestId":3001,"contestType":"RECIPE"} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `80` ký tự bắt đầu bằng `"contest.created:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. SH-EVENTID-0032 — Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.announced` [SH-EVENTID-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0032 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.announced` [SH-EVENTID-0032] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "contest.announced", body)` tạo định danh tất định có độ dài `82` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"contestId":3001,"winnerEntryId":4010}` và gọi `ResolveEventId(null, "contest.announced", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"contest.announced:"`, tổng độ dài `82` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="contest.announced"; body={"contestId":3001,"winnerEntryId":4010} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `82` ký tự bắt đầu bằng `"contest.announced:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. SH-EVENTID-0033 — Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.vote.casted` [SH-EVENTID-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0033 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `contest.vote.casted` [SH-EVENTID-0033] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "contest.vote.casted", body)` tạo định danh tất định có độ dài `84` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"contestId":3001,"entryId":4010,"totalVotes":9}` và gọi `ResolveEventId(null, "contest.vote.casted", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"contest.vote.casted:"`, tổng độ dài `84` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="contest.vote.casted"; body={"contestId":3001,"entryId":4010,"totalVotes":9} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `84` ký tự bắt đầu bằng `"contest.vote.casted:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. SH-EVENTID-0034 — Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.submitted` [SH-EVENTID-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0034 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.submitted` [SH-EVENTID-0034] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "feedback.submitted", body)` tạo định danh tất định có độ dài `83` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"feedbackId":701,"rating":5}` và gọi `ResolveEventId(null, "feedback.submitted", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"feedback.submitted:"`, tổng độ dài `83` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="feedback.submitted"; body={"feedbackId":701,"rating":5} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `83` ký tự bắt đầu bằng `"feedback.submitted:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. SH-EVENTID-0035 — Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.deleted` [SH-EVENTID-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0035 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `feedback.deleted` [SH-EVENTID-0035] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "feedback.deleted", body)` tạo định danh tất định có độ dài `81` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"feedbackId":701}` và gọi `ResolveEventId(null, "feedback.deleted", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"feedback.deleted:"`, tổng độ dài `81` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="feedback.deleted"; body={"feedbackId":701} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `81` ký tự bắt đầu bằng `"feedback.deleted:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. SH-EVENTID-0036 — Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.shared` [SH-EVENTID-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0036 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `recipe.shared` [SH-EVENTID-0036] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "recipe.shared", body)` tạo định danh tất định có độ dài `78` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"recipeId":501,"channel":"LINK"}` và gọi `ResolveEventId(null, "recipe.shared", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"recipe.shared:"`, tổng độ dài `78` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="recipe.shared"; body={"recipeId":501,"channel":"LINK"} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `78` ký tự bắt đầu bằng `"recipe.shared:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. SH-EVENTID-0037 — Sinh khóa fallback SHA-256 chuẩn cho routing key `media.uploaded` [SH-EVENTID-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0037 |
| 3 | **Tên kiểm thử** | Sinh khóa fallback SHA-256 chuẩn cho routing key `media.uploaded` [SH-EVENTID-0037] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId(null, "media.uploaded", body)` tạo định danh tất định có độ dài `79` ký tự (<= 128 ký tự cho khóa chính SQL `ProcessedEvents`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa UTF-8 payload `{"userId":42,"resourceType":"image"}` và gọi `ResolveEventId(null, "media.uploaded", bytes)` hai lần độc lập. 2) Kiểm tra tiền tố `"media.uploaded:"`, tổng độ dài `79` và bảng mã hex chữ hoa. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="media.uploaded"; body={"userId":42,"resourceType":"image"} |
| 8 | **Kết quả mong đợi** | Hai lần gọi trả về cùng một chuỗi dài `79` ký tự bắt đầu bằng `"media.uploaded:"` theo sau bởi 64 ký tự `[0-9A-F]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. SH-EVENTID-0038 — Tính tất định tuyệt đối qua 1.000 lần gọi lặp lại trên cùng span byte UTF-8 [SH-EVENTID-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0038 |
| 3 | **Tên kiểm thử** | Tính tất định tuyệt đối qua 1.000 lần gọi lặp lại trên cùng span byte UTF-8 [SH-EVENTID-0038] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `ResolveEventId` là hàm thuần (pure function) không phụ thuộc đồng hồ hệ thống, seed ngẫu nhiên hay trạng thái tĩnh. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, "recipe.published", utf8Body)` 1.000 lần liên tiếp trong vòng lặp. 2) Đếm số phần tử phân biệt trong `HashSet<string>`. |
| 7 | **Dữ liệu để kiểm thử** | 1.000 lần gọi với cùng body `{"recipeId":501,"title":"Consommé"}` |
| 8 | **Kết quả mong đợi** | `HashSet.Count == 1`; mọi lần gọi cho ra duy nhất một chuỗi EventId. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. SH-EVENTID-0039 — Định dạng thập lục phân viết hoa toàn bộ (`Convert.ToHexString`) tránh lệch collation SQL [SH-EVENTID-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0039 |
| 3 | **Tên kiểm thử** | Định dạng thập lục phân viết hoa toàn bộ (`Convert.ToHexString`) tránh lệch collation SQL [SH-EVENTID-0039] |
| 4 | **Mô tả kiểm thử** | Xác minh phần digest luôn dùng `0-9` và `A-F` (không có `a-f` chữ thường). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, "media.uploaded", utf8Body)` và tách phần chuỗi sau dấu `:`. 2) Kiểm tra regex `^[0-9A-F]{64}$`. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="media.uploaded"; body={"ticketId":"abc"} |
| 8 | **Kết quả mong đợi** | Phần băm khớp tuyệt đối `^[0-9A-F]{64}$`, đồng nhất trên cả SQL Server `CI` và `CS`/`BIN2` collation. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. SH-EVENTID-0040 — Hiệu ứng thác đổ SHA-256 khi thay đổi đúng 1 bit / 1 ký tự trong JSON body (`501` -> `502`) [SH-EVENTID-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0040 |
| 3 | **Tên kiểm thử** | Hiệu ứng thác đổ SHA-256 khi thay đổi đúng 1 bit / 1 ký tự trong JSON body (`501` -> `502`) [SH-EVENTID-0040] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hai sự kiện khác nhau không có `MessageId` không bao giờ bị trùng khóa chống lặp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tính `id1 = ResolveEventId(null, "recipe.published", UTF8("{\"recipeId\":501}"))`. 2) Tính `id2 = ResolveEventId(null, "recipe.published", UTF8("{\"recipeId\":502}"))` và so sánh. |
| 7 | **Dữ liệu để kiểm thử** | Body 1: {"recipeId":501} vs Body 2: {"recipeId":502} |
| 8 | **Kết quả mong đợi** | `id1 != id2`; hai chuỗi hex 64 ký tự khác biệt hoàn toàn, không xảy ra đụng độ giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. SH-EVENTID-0041 — Cách ly không gian tên theo `routingKey` khi hai sự kiện khác loại có cùng chuỗi byte JSON [SH-EVENTID-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0041 |
| 3 | **Tên kiểm thử** | Cách ly không gian tên theo `routingKey` khi hai sự kiện khác loại có cùng chuỗi byte JSON [SH-EVENTID-0041] |
| 4 | **Mô tả kiểm thử** | Đảm bảo cùng một payload JSON gửi trên 2 routing key khác nhau sinh ra 2 `EventId` phân biệt nhờ tiền tố `{routingKey}:`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Dùng cùng mảng byte `{"id":100}` gọi `ResolveEventId` với `"recipe.published"` và `"tip.published"`. 2) So sánh hai kết quả trả về. |
| 7 | **Dữ liệu để kiểm thử** | Same body `{"id":100}` across routingKey `recipe.published` vs `tip.published` |
| 8 | **Kết quả mong đợi** | Phần hex phía sau giống nhau nhưng tiền tố khác nhau (`recipe.published:<HEX>` != `tip.published:<HEX>`), ngăn chặn đụng độ chéo domain. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. SH-EVENTID-0042 — Cô lập lát cắt bộ nhớ `buffer.AsSpan(offset, length)` khi tính SHA-256 fallback [SH-EVENTID-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0042 |
| 3 | **Tên kiểm thử** | Cô lập lát cắt bộ nhớ `buffer.AsSpan(offset, length)` khi tính SHA-256 fallback [SH-EVENTID-0042] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `SHA256.HashData(ReadOnlySpan<byte>)` chỉ băm đúng lát cắt byte của message chứ không băm cả mảng đệm bao quanh. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đặt payload `{"tipId":801}` tại vị trí `[16..29]` của mảng 128 byte chứa dữ liệu ngẫu nhiên ở hai đầu. 2) So sánh `ResolveEventId(null, "tip.published", buffer.AsSpan(16, 13))` với mảng độc lập 13 byte. |
| 7 | **Dữ liệu để kiểm thử** | Sliced ReadOnlySpan<byte> [16..29] vs standalone 13-byte array |
| 8 | **Kết quả mong đợi** | Hai giá trị `EventId` trùng khớp tuyệt đối từng ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. SH-EVENTID-0043 — Kiểm toán Senior QA: Nhạy cảm khoảng trắng JSON khi thiếu `MessageId` (`{"a":1}` vs `{ "a": 1 }`) [SH-EVENTID-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0043 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: Nhạy cảm khoảng trắng JSON khi thiếu `MessageId` (`{"a":1}` vs `{ "a": 1 }`) [SH-EVENTID-0043] |
| 4 | **Mô tả kiểm thử** | Chứng minh fallback `SHA256.HashData(body)` băm trên byte thô (không canonicalize JSON), nên thay đổi khoảng trắng sẽ sinh `EventId` khác nếu thiếu `BasicProperties.MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, "recipe.published", UTF8("{\"recipeId\":501}"))`. 2) Gọi `ResolveEventId(null, "recipe.published", UTF8("{ \"recipeId\": 501 }"))` và đối chiếu. |
| 7 | **Dữ liệu để kiểm thử** | Body A: `{"recipeId":501}` vs Body B: `{ "recipeId": 501 }` (messageId=null) |
| 8 | **Kết quả mong đợi** | Hai `EventId` KHÁC NHAU do byte đầu vào khác nhau; khẳng định quy tắc bắt buộc mọi Outbox Publisher phải gắn `BasicProperties.MessageId` cố định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Ghi chú kiến trúc quan trọng cho cơ chế deduplication khi thiếu MessageId. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. SH-EVENTID-0044 — Kiểm toán Senior QA: Nhạy cảm thứ tự khóa JSON khi thiếu `MessageId` (`{"a":1,"b":2}` vs `{"b":2,"a":1}`) [SH-EVENTID-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0044 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: Nhạy cảm thứ tự khóa JSON khi thiếu `MessageId` (`{"a":1,"b":2}` vs `{"b":2,"a":1}`) [SH-EVENTID-0044] |
| 4 | **Mô tả kiểm thử** | Xác nhận hai object JSON tương đương ngữ nghĩa nhưng đảo thứ tự khóa sẽ cho 2 mã băm SHA-256 khác nhau. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tính `ResolveEventId` với `messageId = null` cho `{"recipeId":501,"isFree":true}` và `{"isFree":true,"recipeId":501}`. 2) So sánh hai kết quả. |
| 7 | **Dữ liệu để kiểm thử** | Body A: `{"recipeId":501,"isFree":true}` vs Body B: `{"isFree":true,"recipeId":501}` |
| 8 | **Kết quả mong đợi** | Hai mã băm SHA-256 khác nhau theo đúng thiết kế băm byte thô của `SHA256.HashData`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. SH-EVENTID-0045 — Khác biệt chuẩn hóa Unicode NFC vs NFD tiếng Việt (`"Phở"` dựng sẵn vs tổ hợp) trên SHA-256 fallback [SH-EVENTID-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0045 |
| 3 | **Tên kiểm thử** | Khác biệt chuẩn hóa Unicode NFC vs NFD tiếng Việt (`"Phở"` dựng sẵn vs tổ hợp) trên SHA-256 fallback [SH-EVENTID-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng `ResolveEventId` băm chính xác dãy byte UTF-8 thực tế mà không tự đổi bảng chuẩn hóa Unicode. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo hai chuỗi `"Phở"` ở dạng `NormalizationForm.FormC` và `NormalizationForm.FormD`, chuyển sang byte UTF-8. 2) Gọi `ResolveEventId(null, "recipe.published", bytes)` cho từng dạng. |
| 7 | **Dữ liệu để kiểm thử** | UTF-8 bytes of 'Phở' (FormC: 5 bytes) vs 'Pho + hook + tilde' (FormD: 7 bytes) |
| 8 | **Kết quả mong đợi** | Trả về 2 mã băm khác nhau tương ứng đúng dãy byte thực tế trên đường truyền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. SH-EVENTID-0046 — Kiểm toán Senior QA: `routingKey` có khoảng trắng thừa (`" recipe.published "`) không được `Trim()` ở nhánh fallback [SH-EVENTID-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0046 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: `routingKey` có khoảng trắng thừa (`" recipe.published "`) không được `Trim()` ở nhánh fallback [SH-EVENTID-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra dòng 25 `IntegrationEventEnvelope.cs`: `return $"{routingKey}:{Convert.ToHexString(hash)}";` ghép trực tiếp `routingKey` mà không gọi `routingKey.Trim()`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, " recipe.published ", UTF8("{\"recipeId\":1}"))`. 2) Quan sát tiền tố trước dấu `:`. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey=" recipe.published "; body={"recipeId":1} |
| 8 | **Kết quả mong đợi** | Kết quả bắt đầu bằng `" recipe.published :"` (giữ nguyên khoảng trắng của `routingKey`), ghi nhận hành vi thực tế để tránh truyền routing key bẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Đối chiếu dòng 25 `IntegrationEventEnvelope.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. SH-EVENTID-0047 — Không ném lỗi khi `routingKey` rỗng `""` và `messageId = null` [SH-EVENTID-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0047 |
| 3 | **Tên kiểm thử** | Không ném lỗi khi `routingKey` rỗng `""` và `messageId = null` [SH-EVENTID-0047] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hàm vẫn an toàn không ném ngoại lệ khi broker giao message từ default exchange hoặc routing key rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, string.Empty, UTF8("{}"))`. 2) Kiểm tra chuỗi trả về. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey=""; body="{}" |
| 8 | **Kết quả mong đợi** | Trả về chuỗi `":<64-HEX>"` dài 65 ký tự, không ném `ArgumentException` hay `NullReferenceException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. SH-EVENTID-0048 — Xử lý `routingKey` chứa nhiều dấu hai chấm (`"atelier:vip:recipe"`) [SH-EVENTID-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0048 |
| 3 | **Tên kiểm thử** | Xử lý `routingKey` chứa nhiều dấu hai chấm (`"atelier:vip:recipe"`) [SH-EVENTID-0048] |
| 4 | **Mô tả kiểm thử** | Đảm bảo chuỗi ghép `{routingKey}:{HEX}` giữ nguyên toàn bộ dấu `:` trong `routingKey`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, "atelier:vip:recipe", UTF8("{\"id\":1}"))`. 2) Kiểm tra tiền tố và vị trí dấu `:` cuối cùng. |
| 7 | **Dữ liệu để kiểm thử** | messageId=null; routingKey="atelier:vip:recipe" |
| 8 | **Kết quả mong đợi** | Trả về `"atelier:vip:recipe:<64-HEX>"`; lưu ý nếu parser tách mã băm cần dùng `LastIndexOf(':')`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. SH-EVENTID-0049 — Phân biệt chữ hoa/thường trong `routingKey` (`"Recipe.Published"` vs `"recipe.published"`) [SH-EVENTID-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0049 |
| 3 | **Tên kiểm thử** | Phân biệt chữ hoa/thường trong `routingKey` (`"Recipe.Published"` vs `"recipe.published"`) [SH-EVENTID-0049] |
| 4 | **Mô tả kiểm thử** | Xác nhận `ResolveEventId` tuân thủ quy ước AMQP 0-9-1 phân biệt hoa-thường trên routing key. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId(null, "Recipe.Published", body)` và `ResolveEventId(null, "recipe.published", body)`. 2) So sánh hai định danh. |
| 7 | **Dữ liệu để kiểm thử** | routingKey='Recipe.Published' vs 'recipe.published' |
| 8 | **Kết quả mong đợi** | Trả về hai chuỗi khác nhau ở phần tiền tố (`Recipe.Published:...` vs `recipe.published:...`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. SH-EVENTID-0050 — Băm chính xác payload chứa cặp surrogate UTF-8 4-byte (emoji đầu bếp `👨‍🍳🔥🍜`) [SH-EVENTID-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0050 |
| 3 | **Tên kiểm thử** | Băm chính xác payload chứa cặp surrogate UTF-8 4-byte (emoji đầu bếp `👨‍🍳🔥🍜`) [SH-EVENTID-0050] |
| 4 | **Mô tả kiểm thử** | Đảm bảo byte chuỗi zero-width-joiner emoji được băm nguyên vẹn không bị thay bằng ký tự lỗi `U+FFFD`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa JSON `{"title":"👨‍🍳🔥🍜"}` sang UTF-8 bytes và gọi `ResolveEventId(null, "recipe.published", bytes)`. 2) Đối chiếu với `Convert.ToHexString(SHA256.HashData(bytes))`. |
| 7 | **Dữ liệu để kiểm thử** | body = UTF8('{"title":"👨‍🍳🔥🍜"}') |
| 8 | **Kết quả mong đợi** | Mã băm khớp tuyệt đối 64 ký tự hex chuẩn SHA-256. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. SH-EVENTID-0051 — An toàn tuyệt đối với payload nhị phân hỏng phi-UTF8 (`0x00, 0xFF, 0x80, 0x7F`) khi ghi log poison message [SH-EVENTID-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0051 |
| 3 | **Tên kiểm thử** | An toàn tuyệt đối với payload nhị phân hỏng phi-UTF8 (`0x00, 0xFF, 0x80, 0x7F`) khi ghi log poison message [SH-EVENTID-0051] |
| 4 | **Mô tả kiểm thử** | Đảm bảo consumer vẫn có thể gọi `ResolveEventId` để lấy ID ghi log trước khi `Deserialize` ném `JsonException`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo mảng byte nhị phân bất kỳ `[0x00, 0xFF, 0x80, 0x7F, 0xFE]` không phải UTF-8 hợp lệ. 2) Gọi `ResolveEventId(null, "recipe.published", rawBinary)`. |
| 7 | **Dữ liệu để kiểm thử** | rawBinary = [0x00, 0xFF, 0x80, 0x7F, 0xFE]; messageId = null |
| 8 | **Kết quả mong đợi** | Hoàn tất thành công không ném lỗi encoding, trả về `recipe.published:<64-HEX>` ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. SH-EVENTID-0052 — Không bị cắt cụt kiểu C-string khi giữa mảng byte có byte NUL (`0x00`) [SH-EVENTID-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0052 |
| 3 | **Tên kiểm thử** | Không bị cắt cụt kiểu C-string khi giữa mảng byte có byte NUL (`0x00`) [SH-EVENTID-0052] |
| 4 | **Mô tả kiểm thử** | Đảm bảo mọi byte sau vị trí `0x00` vẫn tham gia vào phép băm `SHA256.HashData`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo hai mảng 8 byte: `[1, 2, 0, 10, 20, 30, 40, 50]` và `[1, 2, 0, 99, 99, 99, 99, 99]`. 2) So sánh kết quả `ResolveEventId` của hai mảng khi `messageId = null`. |
| 7 | **Dữ liệu để kiểm thử** | Array A vs Array B giống 3 byte đầu `[1, 2, 0]`, khác 5 byte sau NUL |
| 8 | **Kết quả mong đợi** | Hai chuỗi `EventId` khác nhau hoàn toàn; không có hiện tượng dừng đọc tại byte `0x00`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. SH-EVENTID-0053 — Hiệu năng zero-copy với payload lớn 1 MiB (`1.048.576` bytes) qua `ReadOnlySpan<byte>` [SH-EVENTID-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0053 |
| 3 | **Tên kiểm thử** | Hiệu năng zero-copy với payload lớn 1 MiB (`1.048.576` bytes) qua `ReadOnlySpan<byte>` [SH-EVENTID-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng `SHA256.HashData(ReadOnlySpan<byte>)` xử lý khối 1 MiB nhanh và giữ kích thước chuỗi đầu ra cố định. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Cấp phát mảng 1.048.576 byte dữ liệu JSON lặp và gọi `ResolveEventId(null, "contest.created", span)`. 2) Đo thời gian thực thi và kiểm tra độ dài chuỗi kết quả. |
| 7 | **Dữ liệu để kiểm thử** | 1 MiB UTF-8 span; routingKey='contest.created' |
| 8 | **Kết quả mong đợi** | Độ dài chuỗi kết quả cố định `15 + 1 + 64 = 80` ký tự; thời gian băm < 15ms không cấp phát bản sao mảng 1 MiB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. SH-EVENTID-0054 — Kiểm thử chịu tải payload cực lớn 10 MiB không tràn bộ nhớ stack [SH-EVENTID-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0054 |
| 3 | **Tên kiểm thử** | Kiểm thử chịu tải payload cực lớn 10 MiB không tràn bộ nhớ stack [SH-EVENTID-0054] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `SHA256.HashData` không dùng `stackalloc` vượt ngưỡng khi nhận span 10 MiB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo mảng 10 MiB (`10.485.760` bytes) trên heap và truyền `.AsSpan()` vào `ResolveEventId(null, "media.uploaded", span)`. 2) Xác minh kết quả trả về. |
| 7 | **Dữ liệu để kiểm thử** | 10 MiB byte span; routingKey='media.uploaded' |
| 8 | **Kết quả mong đợi** | Không ném `StackOverflowException` hay `OutOfMemoryException`; trả về đúng chuỗi dài `14 + 1 + 64 = 79` ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. SH-EVENTID-0055 — An toàn chuỗi khi `messageId` chứa payload SQL Injection sentinel (`"id'; DROP TABLE ProcessedEvents;--"`) [SH-EVENTID-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0055 |
| 3 | **Tên kiểm thử** | An toàn chuỗi khi `messageId` chứa payload SQL Injection sentinel (`"id'; DROP TABLE ProcessedEvents;--"`) [SH-EVENTID-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh `ResolveEventId` xử lý chuỗi thuần túy và khi kết hợp truy vấn tham số hóa EF Core không gây lỗi cú pháp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId("  id'; DROP TABLE ProcessedEvents;--  ", "recipe.published", body)`. 2) Kiểm tra giá trị trả về. |
| 7 | **Dữ liệu để kiểm thử** | messageId = "  id'; DROP TABLE ProcessedEvents;--  " |
| 8 | **Kết quả mong đợi** | Trả về chuỗi đã `Trim()` nguyên văn như dữ liệu thuần để tầng EF Core truyền qua SQL parameter `@p0` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. SH-EVENTID-0056 — Xử lý `messageId` có ký tự xuống dòng nội bộ (`"id-1\nid-2"`) phục vụ kiểm toán chống Log Forging [SH-EVENTID-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0056 |
| 3 | **Tên kiểm thử** | Xử lý `messageId` có ký tự xuống dòng nội bộ (`"id-1\nid-2"`) phục vụ kiểm toán chống Log Forging [SH-EVENTID-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh `.Trim()` cắt ký tự trắng hai đầu nhưng giữ nguyên `\n` ở giữa chuỗi, ghi nhận lưu ý structured logging. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `ResolveEventId("  id-1\nid-2  ", "tip.published", body)`. 2) Kiểm tra chuỗi kết quả. |
| 7 | **Dữ liệu để kiểm thử** | messageId = "  id-1\nid-2  " |
| 8 | **Kết quả mong đợi** | Trả về `"id-1\nid-2"`; ghi chú QA khuyến nghị consumer dùng structured logging `{EventId}` để chống log injection. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. SH-EVENTID-0057 — Biên `messageId` chỉ có 1 ký tự hợp lệ nằm giữa 500 khoảng trắng hai bên [SH-EVENTID-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0057 |
| 3 | **Tên kiểm thử** | Biên `messageId` chỉ có 1 ký tự hợp lệ nằm giữa 500 khoảng trắng hai bên [SH-EVENTID-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ chính xác của `IsNullOrWhiteSpace` + `Trim()` trên chuỗi đệm dài. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `messageId = new string(' ', 250) + "X" + new string(' ', 250)`. 2) Gọi `ResolveEventId(messageId, "tip.published", body)`. |
| 7 | **Dữ liệu để kiểm thử** | 250 spaces + 'X' + 250 spaces |
| 8 | **Kết quả mong đợi** | Trả về đúng chuỗi 1 ký tự `"X"`, không rơi nhầm sang nhánh SHA-256. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. SH-EVENTID-0058 — Tương thích trực tiếp với `ReadOnlyMemory<byte>.Span` từ `BasicDeliverEventArgs.Body` của RabbitMQ.Client 7.x [SH-EVENTID-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0058 |
| 3 | **Tên kiểm thử** | Tương thích trực tiếp với `ReadOnlyMemory<byte>.Span` từ `BasicDeliverEventArgs.Body` của RabbitMQ.Client 7.x [SH-EVENTID-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh chữ ký `ReadOnlySpan<byte>` nhận thẳng `delivery.Body.Span` mà không cần `.ToArray()`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `ReadOnlyMemory<byte> deliveryBody = Encoding.UTF8.GetBytes("{\"tipId\":801}")`. 2) Gọi đồng thời `ResolveEventId(null, "tip.published", deliveryBody.Span)` và `Deserialize<TipPublishedEvent>(deliveryBody.Span)`. |
| 7 | **Dữ liệu để kiểm thử** | ReadOnlyMemory<byte> simulating BasicDeliverEventArgs.Body |
| 8 | **Kết quả mong đợi** | Cả hai hàm hoạt động trực tiếp trên `.Span` zero-copy, trả về `EventId` ổn định và `TipId == 801`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. SH-EVENTID-0059 — An toàn đa luồng khi 64 luồng gọi `ResolveEventId` đồng thời trên cùng vùng nhớ và vùng nhớ riêng [SH-EVENTID-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0059 |
| 3 | **Tên kiểm thử** | An toàn đa luồng khi 64 luồng gọi `ResolveEventId` đồng thời trên cùng vùng nhớ và vùng nhớ riêng [SH-EVENTID-0059] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `SHA256.HashData` tĩnh hoàn toàn thread-safe dưới tải cao. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chạy 64 task song song, mỗi task gọi 200 lần `ResolveEventId` với cả `messageId != null` và `messageId == null`. 2) Kiểm tra toàn bộ 12.800 kết quả với bảng kỳ vọng tính trước. |
| 7 | **Dữ liệu để kiểm thử** | 64 tasks x 200 calls = 12.800 concurrent ResolveEventId invocations |
| 8 | **Kết quả mong đợi** | 100% kết quả trùng khớp bảng kỳ vọng, 0 race condition hay trộn lẫn kết quả giữa các luồng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. SH-EVENTID-0060 — Chuỗi liên kết hợp đồng đầu-cuối: `RabbitMqOutboxPublisherBase` phát `MessageId` -> Consumer `ResolveEventId` khôi phục đúng khóa [SH-EVENTID-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | SH-EVENTID-0060 |
| 3 | **Tên kiểm thử** | Chuỗi liên kết hợp đồng đầu-cuối: `RabbitMqOutboxPublisherBase` phát `MessageId` -> Consumer `ResolveEventId` khôi phục đúng khóa [SH-EVENTID-0060] |
| 4 | **Mô tả kiểm thử** | Đối chiếu khép kín hợp đồng giữa `OutboxPendingMessage.MessageId` -> `BasicProperties.MessageId` -> `HandleMessageAsync` -> `ResolveEventId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `OutboxPendingMessage(101L, "outbox-guid-101", "recipe.published", jsonPayload)`. 2) Mô phỏng `BasicProperties.MessageId = message.MessageId` đi qua RabbitMQ tới consumer và gọi `ResolveEventId(delivery.BasicProperties.MessageId, delivery.RoutingKey, delivery.Body.Span)`. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPendingMessage.MessageId = 'outbox-guid-101' |
| 8 | **Kết quả mong đợi** | `ResolveEventId` trả về chính xác `"outbox-guid-101"`, đảm bảo idempotency xuyên suốt trường hợp retry at-least-once của Outbox. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs (ResolveEventId). shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs Thiết kế test case chi tiết; chưa chạy thực tế. |
