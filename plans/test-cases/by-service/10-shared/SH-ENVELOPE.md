# SH-ENVELOPE — Tuần tự hóa & Giải tuần tự `IntegrationEventEnvelope<T>`, Legacy Root DTO & 12 Domain Events

- **Service / Thư viện:** `10-shared` — `JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging` (.NET 10)
- **Phạm vi lớp & thành phần:** `IntegrationEventEnvelope<T>`, `IntegrationEventSerializer.Deserialize<T>(ReadOnlySpan<byte>)`, `Deserialize<T>(string)`, `SerializePayload<T>(T)` và toàn bộ **12 record sự kiện tích hợp** (`FeedbackSubmitted`, `FeedbackDeleted`, `RecipeShared`, `ContestCreated`, `ContestWinnerAnnounced`, `ContestVoteCasted`, `MediaUploaded`, `RecipePublished`, `ChefRecipePublished`, `TipPublished`, `SubscriptionActivated`, `SubscriptionExpired`)
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs`, `shared/JamesThew.Shared.Contracts/Events/*.cs`
- **Fixture chuẩn:** 4 dạng wire JSON cho mỗi sự kiện (camelCase `payload` trên UTF-8 `ReadOnlySpan<byte>`, PascalCase `Payload`, legacy direct root DTO từ `SerializePayload`, biên nullable/PII/decimal/long), ma trận 20 mẫu JSON hỏng/null ném `JsonException`, kiểm toán `TryGetProperty` phân biệt hoa-thường (`PAYLOAD`) và kiểm thử 32 luồng song song.
- **Tổng số test case:** **90** (`Critical`: 23 · `Major`: 60 · `Minor`: 7)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `SH-ENVELOPE-0001` | Giải tuần tự FeedbackSubmittedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0001] | Major | Untested |
| 2 | `SH-ENVELOPE-0002` | Giải tuần tự FeedbackSubmittedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0002] | Major | Untested |
| 3 | `SH-ENVELOPE-0003` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackSubmittedEvent [SH-ENVELOPE-0003] | Major | Untested |
| 4 | `SH-ENVELOPE-0004` | Kiểm thử biên contract FeedbackSubmittedEvent: Phản hồi chung ẩn danh (`RecipeId=null, UserId=null, Rating=null`) và kiểm toán chống rò rỉ PII `SenderEmail` [SH-ENVELOPE-0004] | Critical | Untested |
| 5 | `SH-ENVELOPE-0005` | Giải tuần tự FeedbackDeletedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0005] | Major | Untested |
| 6 | `SH-ENVELOPE-0006` | Giải tuần tự FeedbackDeletedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0006] | Major | Untested |
| 7 | `SH-ENVELOPE-0007` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackDeletedEvent [SH-ENVELOPE-0007] | Major | Untested |
| 8 | `SH-ENVELOPE-0008` | Kiểm thử biên contract FeedbackDeletedEvent: Xóa feedback tổng quát không gắn công thức (`RecipeId = null`) [SH-ENVELOPE-0008] | Major | Untested |
| 9 | `SH-ENVELOPE-0009` | Giải tuần tự RecipeSharedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0009] | Major | Untested |
| 10 | `SH-ENVELOPE-0010` | Giải tuần tự RecipeSharedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0010] | Major | Untested |
| 11 | `SH-ENVELOPE-0011` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipeSharedEvent [SH-ENVELOPE-0011] | Major | Untested |
| 12 | `SH-ENVELOPE-0012` | Kiểm thử biên contract RecipeSharedEvent: Guest chia sẻ công thức (`UserId = null`) với `TotalShares = 1` đầu tiên [SH-ENVELOPE-0012] | Major | Untested |
| 13 | `SH-ENVELOPE-0013` | Giải tuần tự ContestCreatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0013] | Major | Untested |
| 14 | `SH-ENVELOPE-0014` | Giải tuần tự ContestCreatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0014] | Major | Untested |
| 15 | `SH-ENVELOPE-0015` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestCreatedEvent [SH-ENVELOPE-0015] | Major | Untested |
| 16 | `SH-ENVELOPE-0016` | Kiểm thử biên contract ContestCreatedEvent: Cuộc thi loại `TIP` có mô tả đa dòng Unicode tiếng Việt và ký tự đặc biệt ẩm thực [SH-ENVELOPE-0016] | Major | Untested |
| 17 | `SH-ENVELOPE-0017` | Giải tuần tự ContestWinnerAnnouncedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0017] | Critical | Untested |
| 18 | `SH-ENVELOPE-0018` | Giải tuần tự ContestWinnerAnnouncedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0018] | Major | Untested |
| 19 | `SH-ENVELOPE-0019` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestWinnerAnnouncedEvent [SH-ENVELOPE-0019] | Major | Untested |
| 20 | `SH-ENVELOPE-0020` | Kiểm thử biên contract ContestWinnerAnnouncedEvent: Tương thích ngược khi producer cũ lược bỏ tham số mặc định `winnerUserId` và `adminComment = null` (bài dự thi của Guest) [SH-ENVELOPE-0020] | Critical | Untested |
| 21 | `SH-ENVELOPE-0021` | Giải tuần tự ContestVoteCastedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0021] | Major | Untested |
| 22 | `SH-ENVELOPE-0022` | Giải tuần tự ContestVoteCastedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0022] | Major | Untested |
| 23 | `SH-ENVELOPE-0023` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestVoteCastedEvent [SH-ENVELOPE-0023] | Major | Untested |
| 24 | `SH-ENVELOPE-0024` | Kiểm thử biên contract ContestVoteCastedEvent: Biên số lượt bình chọn lớn (`TotalVotes = int.MaxValue`) cho sự kiện realtime leaderboard [SH-ENVELOPE-0024] | Major | Untested |
| 25 | `SH-ENVELOPE-0025` | Giải tuần tự MediaUploadedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0025] | Major | Untested |
| 26 | `SH-ENVELOPE-0026` | Giải tuần tự MediaUploadedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0026] | Major | Untested |
| 27 | `SH-ENVELOPE-0027` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho MediaUploadedEvent [SH-ENVELOPE-0027] | Major | Untested |
| 28 | `SH-ENVELOPE-0028` | Kiểm thử biên contract MediaUploadedEvent: Tệp video 4K dung lượng vượt biên `Int32.MaxValue` (`UploadedBytes = 5368709120L` ~ 5 GiB trên kiểu `long`) [SH-ENVELOPE-0028] | Major | Untested |
| 29 | `SH-ENVELOPE-0029` | Giải tuần tự RecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0029] | Critical | Untested |
| 30 | `SH-ENVELOPE-0030` | Giải tuần tự RecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0030] | Major | Untested |
| 31 | `SH-ENVELOPE-0031` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipePublishedEvent [SH-ENVELOPE-0031] | Critical | Untested |
| 32 | `SH-ENVELOPE-0032` | Kiểm thử biên contract RecipePublishedEvent: Công thức miễn phí (`IsFree = true`) định dạng `Video` phục vụ lọc thông báo thành viên [SH-ENVELOPE-0032] | Critical | Untested |
| 33 | `SH-ENVELOPE-0033` | Giải tuần tự ChefRecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0033] | Major | Untested |
| 34 | `SH-ENVELOPE-0034` | Giải tuần tự ChefRecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0034] | Major | Untested |
| 35 | `SH-ENVELOPE-0035` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ChefRecipePublishedEvent [SH-ENVELOPE-0035] | Major | Untested |
| 36 | `SH-ENVELOPE-0036` | Kiểm thử biên contract ChefRecipePublishedEvent: Sự kiện VIP Pub/Sub của Chef có tên đầu bếp dấu tiếng Việt phức hợp (`ChefName = "Đầu bếp Nguyễn Hải Đăng"`) [SH-ENVELOPE-0036] | Major | Untested |
| 37 | `SH-ENVELOPE-0037` | Giải tuần tự TipPublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0037] | Major | Untested |
| 38 | `SH-ENVELOPE-0038` | Giải tuần tự TipPublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0038] | Major | Untested |
| 39 | `SH-ENVELOPE-0039` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho TipPublishedEvent [SH-ENVELOPE-0039] | Major | Untested |
| 40 | `SH-ENVELOPE-0040` | Kiểm thử biên contract TipPublishedEvent: Mẹo trả phí dành riêng hội viên (`IsFree = false`) với `TipId` biên lớn [SH-ENVELOPE-0040] | Major | Untested |
| 41 | `SH-ENVELOPE-0041` | Giải tuần tự SubscriptionActivatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0041] | Critical | Untested |
| 42 | `SH-ENVELOPE-0042` | Giải tuần tự SubscriptionActivatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0042] | Major | Untested |
| 43 | `SH-ENVELOPE-0043` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionActivatedEvent [SH-ENVELOPE-0043] | Critical | Untested |
| 44 | `SH-ENVELOPE-0044` | Kiểm thử biên contract SubscriptionActivatedEvent: Độ chính xác tiền tệ `decimal Amount = 10.00m` cho gói `MONTHLY` 30 ngày không sai số dấu phẩy động [SH-ENVELOPE-0044] | Critical | Untested |
| 45 | `SH-ENVELOPE-0045` | Giải tuần tự SubscriptionExpiredEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0045] | Critical | Untested |
| 46 | `SH-ENVELOPE-0046` | Giải tuần tự SubscriptionExpiredEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0046] | Major | Untested |
| 47 | `SH-ENVELOPE-0047` | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionExpiredEvent [SH-ENVELOPE-0047] | Major | Untested |
| 48 | `SH-ENVELOPE-0048` | Kiểm thử biên contract SubscriptionExpiredEvent: Email hội viên chứa dấu cộng sub-addressing (`user+vip@atelier.example.test`) khi hết hạn gói [SH-ENVELOPE-0048] | Critical | Untested |
| 49 | `SH-ENVELOPE-0049` | Envelope có `"payload": null` ném `JsonException` tường minh [SH-ENVELOPE-0049] | Critical | Untested |
| 50 | `SH-ENVELOPE-0050` | Envelope PascalCase có `"Payload": null` trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0050] | Critical | Untested |
| 51 | `SH-ENVELOPE-0051` | Chuỗi JSON gốc là literal `"null"` ném `JsonException` [SH-ENVELOPE-0051] | Critical | Untested |
| 52 | `SH-ENVELOPE-0052` | Chuỗi JSON rỗng `""` ném `JsonException` [SH-ENVELOPE-0052] | Major | Untested |
| 53 | `SH-ENVELOPE-0053` | Chuỗi chỉ gồm khoảng trắng `"   \r\n\t "` ném `JsonException` [SH-ENVELOPE-0053] | Major | Untested |
| 54 | `SH-ENVELOPE-0054` | Span byte rỗng `ReadOnlySpan<byte>.Empty` ném `JsonException` [SH-ENVELOPE-0054] | Critical | Untested |
| 55 | `SH-ENVELOPE-0055` | JSON bị cắt cụt giữa chừng (`{"payload":{"recipeId":501`) ném `JsonException` [SH-ENVELOPE-0055] | Critical | Untested |
| 56 | `SH-ENVELOPE-0056` | JSON hợp lệ nhưng thừa rác ký tự phía sau (`{"recipeId":501}GARBAGE`) ném `JsonException` [SH-ENVELOPE-0056] | Major | Untested |
| 57 | `SH-ENVELOPE-0057` | Root JSON là mảng `[{"recipeId":501}]` thay vì Object ném `JsonException` [SH-ENVELOPE-0057] | Major | Untested |
| 58 | `SH-ENVELOPE-0058` | Root JSON là kiểu nguyên thủy số hoặc boolean (`12345`) ném `JsonException` [SH-ENVELOPE-0058] | Minor | Untested |
| 59 | `SH-ENVELOPE-0059` | Trường `payload` chứa chuỗi nguyên thủy thay vì JSON Object (`{"payload":"invalid"}`) ném `JsonException` [SH-ENVELOPE-0059] | Major | Untested |
| 60 | `SH-ENVELOPE-0060` | Sai kiểu dữ liệu trường số `recipeId` truyền chuỗi chữ (`"recipeId":"five"`) ném `JsonException` [SH-ENVELOPE-0060] | Major | Untested |
| 61 | `SH-ENVELOPE-0061` | Định dạng `Guid` sai trong `MediaUploadedEvent.TicketId` (`"not-a-guid"`) ném `JsonException` [SH-ENVELOPE-0061] | Major | Untested |
| 62 | `SH-ENVELOPE-0062` | Định dạng ngày tháng `DateTime` phi chuẩn ISO-8601 (`"31/02/2026"`) ném `JsonException` [SH-ENVELOPE-0062] | Major | Untested |
| 63 | `SH-ENVELOPE-0063` | Tràn số nguyên 32-bit trên `int RecipeId` (`9999999999999`) ném `JsonException` [SH-ENVELOPE-0063] | Major | Untested |
| 64 | `SH-ENVELOPE-0064` | Dãy byte UTF-8 hỏng (`0xFF, 0xFE` giữa chuỗi JSON) trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0064] | Major | Untested |
| 65 | `SH-ENVELOPE-0065` | Kiểm toán tiền tố UTF-8 BOM (`EF BB BF`) đứng đầu `ReadOnlySpan<byte>` từ producer ngoài [SH-ENVELOPE-0065] | Major | Untested |
| 66 | `SH-ENVELOPE-0066` | Chống DoS JSON lồng nhau vượt quá độ sâu mặc định 64 cấp (`MaxDepth = 64`) [SH-ENVELOPE-0066] | Critical | Untested |
| 67 | `SH-ENVELOPE-0067` | JSON chứa chú thích kiểu C (`/* comment */ {"tipId": 1}`) bị từ chối mặc định [SH-ENVELOPE-0067] | Minor | Untested |
| 68 | `SH-ENVELOPE-0068` | JSON có dấu phẩy thừa cuối object (`{"tipId":1,}`) bị từ chối mặc định [SH-ENVELOPE-0068] | Minor | Untested |
| 69 | `SH-ENVELOPE-0069` | Kiểm toán Senior QA: Khóa envelope viết hoa toàn bộ `"PAYLOAD"` không khớp `TryGetProperty` phân biệt hoa-thường [SH-ENVELOPE-0069] | Critical | Untested |
| 70 | `SH-ENVELOPE-0070` | Kiểm toán khóa envelope pha trộn hoa-thường `"pAyLoAd"` rơi xuống nhánh legacy root [SH-ENVELOPE-0070] | Major | Untested |
| 71 | `SH-ENVELOPE-0071` | Ưu tiên khóa `"payload"` (camelCase) khi một JSON Object chứa đồng thời cả `"payload"` và `"Payload"` [SH-ENVELOPE-0071] | Minor | Untested |
| 72 | `SH-ENVELOPE-0072` | Xử lý khóa `"payload"` bị trùng lặp hai lần trong cùng object JSON (ngữ nghĩa last-wins của `JsonElement`) [SH-ENVELOPE-0072] | Minor | Untested |
| 73 | `SH-ENVELOPE-0073` | Tương thích tiến (Forward Compatibility) khi `SchemaVersion = 2` bổ sung trường lạ ở cả envelope và `payload` [SH-ENVELOPE-0073] | Critical | Untested |
| 74 | `SH-ENVELOPE-0074` | Bất biến và so sánh giá trị (Value Equality & `with` expression) của record `IntegrationEventEnvelope<T>` [SH-ENVELOPE-0074] | Major | Untested |
| 75 | `SH-ENVELOPE-0075` | Kiểm toán định dạng đầu ra PascalCase của `IntegrationEventSerializer.SerializePayload<T>` [SH-ENVELOPE-0075] | Major | Untested |
| 76 | `SH-ENVELOPE-0076` | Bảo toàn ký tự Unicode tiếng Việt tổ hợp và ký hiệu ẩm thực qua `SerializePayload` -> `Deserialize` [SH-ENVELOPE-0076] | Major | Untested |
| 77 | `SH-ENVELOPE-0077` | Xử lý an toàn chuỗi chứa thẻ HTML/XSS sentinel (`<script>alert('qa')</script>`) trong payload [SH-ENVELOPE-0077] | Major | Untested |
| 78 | `SH-ENVELOPE-0078` | Cô lập bộ nhớ khi `Deserialize<T>(ReadOnlySpan<byte>)` đọc lát cắt `AsSpan(offset, length)` giữa mảng đệm lớn [SH-ENVELOPE-0078] | Major | Untested |
| 79 | `SH-ENVELOPE-0079` | Không nhận nhầm chuỗi văn bản `"\"payload\":"` nằm bên trong giá trị string của legacy root DTO [SH-ENVELOPE-0079] | Major | Untested |
| 80 | `SH-ENVELOPE-0080` | Ba trạng thái của `ContestWinnerAnnouncedEvent.WinnerUserId`: số nguyên dương, `null` tường minh và vắng khóa JSON [SH-ENVELOPE-0080] | Major | Untested |
| 81 | `SH-ENVELOPE-0081` | Biên số thập phân tài chính `0.00m`, `0.01m` và `99999.99m` trên `SubscriptionActivatedEvent.Amount` [SH-ENVELOPE-0081] | Critical | Untested |
| 82 | `SH-ENVELOPE-0082` | Bảo toàn `DateTimeKind.Utc` với hậu tố `Z` so với chuỗi có offset múi giờ `+07:00` [SH-ENVELOPE-0082] | Major | Untested |
| 83 | `SH-ENVELOPE-0083` | Khớp tên thuộc tính bên trong `payload` không phân biệt hoa-thường (`RECIPEID`, `TITLE`, `ISFREE` viết hoa toàn bộ) [SH-ENVELOPE-0083] | Major | Untested |
| 84 | `SH-ENVELOPE-0084` | Kiểm toán hành vi object rỗng `{}` ở chế độ direct DTO không có `[JsonRequired]` [SH-ENVELOPE-0084] | Major | Untested |
| 85 | `SH-ENVELOPE-0085` | Envelope có `"payload": {}` (object rỗng khác `null`) không kích hoạt lỗi null-payload [SH-ENVELOPE-0085] | Minor | Untested |
| 86 | `SH-ENVELOPE-0086` | Hiệu năng và toàn vẹn dữ liệu với payload kích thước lớn 64 KB (`ContestCreatedEvent.Description` dài) [SH-ENVELOPE-0086] | Minor | Untested |
| 87 | `SH-ENVELOPE-0087` | An toàn đa luồng (Thread-Safety) của `IntegrationEventSerializer.JsonOptions` tĩnh khi 32 tác vụ chạy song song [SH-ENVELOPE-0087] | Critical | Untested |
| 88 | `SH-ENVELOPE-0088` | Tích hợp đầu-cuối: Producer tuần tự hóa nguyên khối `IntegrationEventEnvelope<T>` bằng `JsonSerializer.Serialize` mặc định [SH-ENVELOPE-0088] | Critical | Untested |
| 89 | `SH-ENVELOPE-0089` | Tích hợp đầu-cuối: Producer tuần tự hóa `IntegrationEventEnvelope<T>` với `JsonSerializerDefaults.Web` (camelCase) [SH-ENVELOPE-0089] | Critical | Untested |
| 90 | `SH-ENVELOPE-0090` | Chốt chặn an toàn khi `SerializePayload<RecipePublishedEvent?>(null)` sinh chuỗi `"null"` và consumer từ chối [SH-ENVELOPE-0090] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. SH-ENVELOPE-0001 — Giải tuần tự FeedbackSubmittedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0001 |
| 3 | **Tên kiểm thử** | Giải tuần tự FeedbackSubmittedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<FeedbackSubmittedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `FeedbackSubmittedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440001","eventType":"feedback.submitted","schemaVersion":1,"correlationId":"corr-qa-01","producer":"community-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"feedbackId":701,"recipeId":501,"userId":42,"senderName":"Minh Quân","rating":5,"submittedAt":"2026-07-01T10:15:30Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `FeedbackSubmittedEvent` khác null với giá trị khớp tuyệt đối (FeedbackId=701, RecipeId=501, UserId=42, SenderName='Minh Quân', Rating=5, SubmittedAt=2026-07-01T10:15:30Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. SH-ENVELOPE-0002 — Giải tuần tự FeedbackSubmittedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0002 |
| 3 | **Tên kiểm thử** | Giải tuần tự FeedbackSubmittedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0002] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `FeedbackSubmittedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440001","EventType":"feedback.submitted","SchemaVersion":1,"CorrelationId":"corr-pas-01","Producer":"community-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"FeedbackId":701,"RecipeId":501,"UserId":42,"SenderName":"Minh Quân","Rating":5,"SubmittedAt":"2026-07-01T10:15:30Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `FeedbackSubmittedEvent` đầy đủ dữ liệu (FeedbackId=701, RecipeId=501, UserId=42, SenderName='Minh Quân', Rating=5, SubmittedAt=2026-07-01T10:15:30Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. SH-ENVELOPE-0003 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackSubmittedEvent [SH-ENVELOPE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0003 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackSubmittedEvent [SH-ENVELOPE-0003] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<FeedbackSubmittedEvent>` (không bọc envelope) và consumer gọi `Deserialize<FeedbackSubmittedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `FeedbackSubmittedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<FeedbackSubmittedEvent>(string)` và `Deserialize<FeedbackSubmittedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `FeedbackSubmittedEvent`: {"FeedbackId":701,"RecipeId":501,"UserId":42,"SenderName":"Minh Quân","Rating":5,"SubmittedAt":"2026-07-01T10:15:30Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<FeedbackSubmittedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (FeedbackId=701, RecipeId=501, UserId=42, SenderName='Minh Quân', Rating=5, SubmittedAt=2026-07-01T10:15:30Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. SH-ENVELOPE-0004 — Kiểm thử biên contract FeedbackSubmittedEvent: Phản hồi chung ẩn danh (`RecipeId=null, UserId=null, Rating=null`) và kiểm toán chống rò rỉ PII `SenderEmail` [SH-ENVELOPE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0004 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract FeedbackSubmittedEvent: Phản hồi chung ẩn danh (`RecipeId=null, UserId=null, Rating=null`) và kiểm toán chống rò rỉ PII `SenderEmail` [SH-ENVELOPE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `FeedbackSubmittedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `FeedbackSubmittedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"feedback.submitted","schemaVersion":1,"payload":{"feedbackId":702,"recipeId":null,"userId":null,"senderName":"Khách Ẩn Danh","rating":null,"senderEmail":"secret@qa.test","submittedAt":"2026-07-01T11:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Record `FeedbackSubmittedEvent` giữ nguyên `RecipeId == null`, `UserId == null`, `Rating == null`; trường thừa `senderEmail` bị bỏ qua và không tồn tại property `SenderEmail` trên contract công khai. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. SH-ENVELOPE-0005 — Giải tuần tự FeedbackDeletedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0005 |
| 3 | **Tên kiểm thử** | Giải tuần tự FeedbackDeletedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<FeedbackDeletedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `FeedbackDeletedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440002","eventType":"feedback.deleted","schemaVersion":1,"correlationId":"corr-qa-02","producer":"community-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"feedbackId":701,"recipeId":501,"deletedAt":"2026-07-02T08:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `FeedbackDeletedEvent` khác null với giá trị khớp tuyệt đối (FeedbackId=701, RecipeId=501, DeletedAt=2026-07-02T08:00:00Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. SH-ENVELOPE-0006 — Giải tuần tự FeedbackDeletedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0006 |
| 3 | **Tên kiểm thử** | Giải tuần tự FeedbackDeletedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0006] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `FeedbackDeletedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440002","EventType":"feedback.deleted","SchemaVersion":1,"CorrelationId":"corr-pas-02","Producer":"community-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"FeedbackId":701,"RecipeId":501,"DeletedAt":"2026-07-02T08:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `FeedbackDeletedEvent` đầy đủ dữ liệu (FeedbackId=701, RecipeId=501, DeletedAt=2026-07-02T08:00:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. SH-ENVELOPE-0007 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackDeletedEvent [SH-ENVELOPE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0007 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho FeedbackDeletedEvent [SH-ENVELOPE-0007] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<FeedbackDeletedEvent>` (không bọc envelope) và consumer gọi `Deserialize<FeedbackDeletedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `FeedbackDeletedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<FeedbackDeletedEvent>(string)` và `Deserialize<FeedbackDeletedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `FeedbackDeletedEvent`: {"FeedbackId":701,"RecipeId":501,"DeletedAt":"2026-07-02T08:00:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<FeedbackDeletedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (FeedbackId=701, RecipeId=501, DeletedAt=2026-07-02T08:00:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. SH-ENVELOPE-0008 — Kiểm thử biên contract FeedbackDeletedEvent: Xóa feedback tổng quát không gắn công thức (`RecipeId = null`) [SH-ENVELOPE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0008 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract FeedbackDeletedEvent: Xóa feedback tổng quát không gắn công thức (`RecipeId = null`) [SH-ENVELOPE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `FeedbackDeletedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `FeedbackDeletedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"feedback.deleted","schemaVersion":1,"payload":{"feedbackId":709,"recipeId":null,"deletedAt":"2026-07-02T09:30:00Z"}} |
| 8 | **Kết quả mong đợi** | Giải tuần tự thành công với `FeedbackId == 709`, `RecipeId == null`, `DeletedAt == 2026-07-02T09:30:00Z` để Catalog engagement consumer bỏ qua cập nhật điểm công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. SH-ENVELOPE-0009 — Giải tuần tự RecipeSharedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0009 |
| 3 | **Tên kiểm thử** | Giải tuần tự RecipeSharedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<RecipeSharedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `RecipeSharedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440003","eventType":"recipe.shared","schemaVersion":1,"correlationId":"corr-qa-03","producer":"community-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"recipeId":501,"userId":42,"channel":"FACEBOOK","totalShares":128,"sharedAt":"2026-07-03T14:20:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `RecipeSharedEvent` khác null với giá trị khớp tuyệt đối (RecipeId=501, UserId=42, Channel='FACEBOOK', TotalShares=128, SharedAt=2026-07-03T14:20:00Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. SH-ENVELOPE-0010 — Giải tuần tự RecipeSharedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0010 |
| 3 | **Tên kiểm thử** | Giải tuần tự RecipeSharedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0010] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `RecipeSharedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440003","EventType":"recipe.shared","SchemaVersion":1,"CorrelationId":"corr-pas-03","Producer":"community-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"RecipeId":501,"UserId":42,"Channel":"FACEBOOK","TotalShares":128,"SharedAt":"2026-07-03T14:20:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `RecipeSharedEvent` đầy đủ dữ liệu (RecipeId=501, UserId=42, Channel='FACEBOOK', TotalShares=128, SharedAt=2026-07-03T14:20:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. SH-ENVELOPE-0011 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipeSharedEvent [SH-ENVELOPE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0011 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipeSharedEvent [SH-ENVELOPE-0011] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<RecipeSharedEvent>` (không bọc envelope) và consumer gọi `Deserialize<RecipeSharedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `RecipeSharedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<RecipeSharedEvent>(string)` và `Deserialize<RecipeSharedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `RecipeSharedEvent`: {"RecipeId":501,"UserId":42,"Channel":"FACEBOOK","TotalShares":128,"SharedAt":"2026-07-03T14:20:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<RecipeSharedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (RecipeId=501, UserId=42, Channel='FACEBOOK', TotalShares=128, SharedAt=2026-07-03T14:20:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. SH-ENVELOPE-0012 — Kiểm thử biên contract RecipeSharedEvent: Guest chia sẻ công thức (`UserId = null`) với `TotalShares = 1` đầu tiên [SH-ENVELOPE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0012 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract RecipeSharedEvent: Guest chia sẻ công thức (`UserId = null`) với `TotalShares = 1` đầu tiên [SH-ENVELOPE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `RecipeSharedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `RecipeSharedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"recipe.shared","schemaVersion":1,"payload":{"recipeId":501,"userId":null,"channel":"COPY_LINK","totalShares":1,"sharedAt":"2026-07-03T15:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Record nhận đúng `UserId == null`, `Channel == "COPY_LINK"`, `TotalShares == 1` không phát sinh lỗi ép kiểu nullable int. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/CommunityEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. SH-ENVELOPE-0013 — Giải tuần tự ContestCreatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0013 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestCreatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<ContestCreatedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `ContestCreatedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440004","eventType":"contest.created","schemaVersion":1,"correlationId":"corr-qa-04","producer":"contest-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"contestId":3001,"title":"Autumn Risotto Cup","description":"Thi nấu Risotto nấm truffle","contestType":"RECIPE","startDate":"2026-08-01T00:00:00Z","endDate":"2026-08-31T23:59:59Z","createdBy":1,"creatorName":"Chef James Thew","createdAt":"2026-07-15T08:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `ContestCreatedEvent` khác null với giá trị khớp tuyệt đối (ContestId=3001, ContestType='RECIPE', CreatedBy=1, StartDate < EndDate); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. SH-ENVELOPE-0014 — Giải tuần tự ContestCreatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0014 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestCreatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0014] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `ContestCreatedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440004","EventType":"contest.created","SchemaVersion":1,"CorrelationId":"corr-pas-04","Producer":"contest-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"ContestId":3001,"Title":"Autumn Risotto Cup","Description":"Thi nấu Risotto nấm truffle","ContestType":"RECIPE","StartDate":"2026-08-01T00:00:00Z","EndDate":"2026-08-31T23:59:59Z","CreatedBy":1,"CreatorName":"Chef James Thew","CreatedAt":"2026-07-15T08:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `ContestCreatedEvent` đầy đủ dữ liệu (ContestId=3001, ContestType='RECIPE', CreatedBy=1, StartDate < EndDate). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. SH-ENVELOPE-0015 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestCreatedEvent [SH-ENVELOPE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0015 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestCreatedEvent [SH-ENVELOPE-0015] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<ContestCreatedEvent>` (không bọc envelope) và consumer gọi `Deserialize<ContestCreatedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `ContestCreatedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<ContestCreatedEvent>(string)` và `Deserialize<ContestCreatedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `ContestCreatedEvent`: {"ContestId":3001,"Title":"Autumn Risotto Cup","Description":"Thi nấu Risotto nấm truffle","ContestType":"RECIPE","StartDate":"2026-08-01T00:00:00Z","EndDate":"2026-08-31T23:59:59Z","CreatedBy":1,"CreatorName":"Chef James Thew","CreatedAt":"2026-07-15T08:00:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<ContestCreatedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (ContestId=3001, ContestType='RECIPE', CreatedBy=1, StartDate < EndDate). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. SH-ENVELOPE-0016 — Kiểm thử biên contract ContestCreatedEvent: Cuộc thi loại `TIP` có mô tả đa dòng Unicode tiếng Việt và ký tự đặc biệt ẩm thực [SH-ENVELOPE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0016 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract ContestCreatedEvent: Cuộc thi loại `TIP` có mô tả đa dòng Unicode tiếng Việt và ký tự đặc biệt ẩm thực [SH-ENVELOPE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `ContestCreatedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `ContestCreatedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"contest.created","schemaVersion":1,"payload":{"contestId":3002,"title":"Mẹo Dao Bếp 85°C","description":"Bước 1: Mài đá #1000\nBước 2: Liếc da","contestType":"TIP","startDate":"2026-09-01T00:00:00Z","endDate":"2026-09-15T23:59:59Z","createdBy":1,"creatorName":"Admin Atelier","createdAt":"2026-08-20T07:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Toàn bộ 9 thuộc tính của `ContestCreatedEvent` bảo toàn chính xác dấu tiếng Việt, ký tự `°` và xuống dòng `\n`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. SH-ENVELOPE-0017 — Giải tuần tự ContestWinnerAnnouncedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0017 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestWinnerAnnouncedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<ContestWinnerAnnouncedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `ContestWinnerAnnouncedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440005","eventType":"contest.announced","schemaVersion":1,"correlationId":"corr-qa-05","producer":"contest-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"contestId":3001,"contestTitle":"Autumn Risotto Cup","winnerEntryId":4010,"winnerName":"Lê Hoàng","winnerEmail":"hoang.winner@qa.test","prizeDetails":"Bộ dao Nhật Damascus","adminComment":"Kỹ thuật nhũ hóa xuất sắc","publishedAt":"2026-09-01T12:00:00Z","winnerUserId":88}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `ContestWinnerAnnouncedEvent` khác null với giá trị khớp tuyệt đối (ContestId=3001, WinnerEntryId=4010, WinnerUserId=88, AdminComment có giá trị); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. SH-ENVELOPE-0018 — Giải tuần tự ContestWinnerAnnouncedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0018 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestWinnerAnnouncedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0018] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `ContestWinnerAnnouncedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440005","EventType":"contest.announced","SchemaVersion":1,"CorrelationId":"corr-pas-05","Producer":"contest-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"ContestId":3001,"ContestTitle":"Autumn Risotto Cup","WinnerEntryId":4010,"WinnerName":"Lê Hoàng","WinnerEmail":"hoang.winner@qa.test","PrizeDetails":"Bộ dao Nhật Damascus","AdminComment":"Kỹ thuật nhũ hóa xuất sắc","PublishedAt":"2026-09-01T12:00:00Z","WinnerUserId":88}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `ContestWinnerAnnouncedEvent` đầy đủ dữ liệu (ContestId=3001, WinnerEntryId=4010, WinnerUserId=88, AdminComment có giá trị). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. SH-ENVELOPE-0019 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestWinnerAnnouncedEvent [SH-ENVELOPE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0019 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestWinnerAnnouncedEvent [SH-ENVELOPE-0019] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<ContestWinnerAnnouncedEvent>` (không bọc envelope) và consumer gọi `Deserialize<ContestWinnerAnnouncedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `ContestWinnerAnnouncedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<ContestWinnerAnnouncedEvent>(string)` và `Deserialize<ContestWinnerAnnouncedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `ContestWinnerAnnouncedEvent`: {"ContestId":3001,"ContestTitle":"Autumn Risotto Cup","WinnerEntryId":4010,"WinnerName":"Lê Hoàng","WinnerEmail":"hoang.winner@qa.test","PrizeDetails":"Bộ dao Nhật Damascus","AdminComment":"Kỹ thuật nhũ hóa xuất sắc","PublishedAt":"2026-09-01T12:00:00Z","WinnerUserId":88} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<ContestWinnerAnnouncedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (ContestId=3001, WinnerEntryId=4010, WinnerUserId=88, AdminComment có giá trị). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. SH-ENVELOPE-0020 — Kiểm thử biên contract ContestWinnerAnnouncedEvent: Tương thích ngược khi producer cũ lược bỏ tham số mặc định `winnerUserId` và `adminComment = null` (bài dự thi của Guest) [SH-ENVELOPE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0020 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract ContestWinnerAnnouncedEvent: Tương thích ngược khi producer cũ lược bỏ tham số mặc định `winnerUserId` và `adminComment = null` (bài dự thi của Guest) [SH-ENVELOPE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `ContestWinnerAnnouncedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `ContestWinnerAnnouncedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"contest.announced","schemaVersion":1,"payload":{"contestId":3001,"contestTitle":"Autumn Risotto Cup","winnerEntryId":4011,"winnerName":"Guest Chef","winnerEmail":"guest.winner@qa.test","prizeDetails":"Học bổng Atelier","adminComment":null,"publishedAt":"2026-09-01T12:05:00Z"}} |
| 8 | **Kết quả mong đợi** | Tham số constructor mặc định `int? WinnerUserId = null` hoạt động đúng khi khóa JSON vắng mặt; `WinnerUserId == null` và `AdminComment == null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. SH-ENVELOPE-0021 — Giải tuần tự ContestVoteCastedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0021 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestVoteCastedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<ContestVoteCastedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `ContestVoteCastedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440006","eventType":"contest.vote.casted","schemaVersion":1,"correlationId":"corr-qa-06","producer":"contest-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"contestId":3001,"entryId":4010,"totalVotes":256,"votedAt":"2026-08-20T18:45:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `ContestVoteCastedEvent` khác null với giá trị khớp tuyệt đối (ContestId=3001, EntryId=4010, TotalVotes=256, VotedAt=2026-08-20T18:45:00Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. SH-ENVELOPE-0022 — Giải tuần tự ContestVoteCastedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0022 |
| 3 | **Tên kiểm thử** | Giải tuần tự ContestVoteCastedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `ContestVoteCastedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440006","EventType":"contest.vote.casted","SchemaVersion":1,"CorrelationId":"corr-pas-06","Producer":"contest-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"ContestId":3001,"EntryId":4010,"TotalVotes":256,"VotedAt":"2026-08-20T18:45:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `ContestVoteCastedEvent` đầy đủ dữ liệu (ContestId=3001, EntryId=4010, TotalVotes=256, VotedAt=2026-08-20T18:45:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. SH-ENVELOPE-0023 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestVoteCastedEvent [SH-ENVELOPE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0023 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ContestVoteCastedEvent [SH-ENVELOPE-0023] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<ContestVoteCastedEvent>` (không bọc envelope) và consumer gọi `Deserialize<ContestVoteCastedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `ContestVoteCastedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<ContestVoteCastedEvent>(string)` và `Deserialize<ContestVoteCastedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `ContestVoteCastedEvent`: {"ContestId":3001,"EntryId":4010,"TotalVotes":256,"VotedAt":"2026-08-20T18:45:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<ContestVoteCastedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (ContestId=3001, EntryId=4010, TotalVotes=256, VotedAt=2026-08-20T18:45:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. SH-ENVELOPE-0024 — Kiểm thử biên contract ContestVoteCastedEvent: Biên số lượt bình chọn lớn (`TotalVotes = int.MaxValue`) cho sự kiện realtime leaderboard [SH-ENVELOPE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0024 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract ContestVoteCastedEvent: Biên số lượt bình chọn lớn (`TotalVotes = int.MaxValue`) cho sự kiện realtime leaderboard [SH-ENVELOPE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `ContestVoteCastedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `ContestVoteCastedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"contest.vote.casted","schemaVersion":1,"payload":{"contestId":3001,"entryId":4010,"totalVotes":2147483647,"votedAt":"2026-08-31T23:59:58Z"}} |
| 8 | **Kết quả mong đợi** | Giải tuần tự chính xác `TotalVotes == 2147483647` mà không bị tràn số hay mất độ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. SH-ENVELOPE-0025 — Giải tuần tự MediaUploadedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0025 |
| 3 | **Tên kiểm thử** | Giải tuần tự MediaUploadedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<MediaUploadedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `MediaUploadedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440007","eventType":"media.uploaded","schemaVersion":1,"correlationId":"corr-qa-07","producer":"media-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"ticketId":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","userId":42,"resourceType":"image","format":"webp","uploadedBytes":2097152,"secureUrl":"https://res.cloudinary.com/qa-atelier/image/upload/v1/recipes/501.webp","completedAt":"2026-07-04T09:10:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `MediaUploadedEvent` khác null với giá trị khớp tuyệt đối (TicketId=aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee, ResourceType='image', UploadedBytes=2097152); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/MediaEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. SH-ENVELOPE-0026 — Giải tuần tự MediaUploadedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0026 |
| 3 | **Tên kiểm thử** | Giải tuần tự MediaUploadedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0026] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `MediaUploadedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440007","EventType":"media.uploaded","SchemaVersion":1,"CorrelationId":"corr-pas-07","Producer":"media-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"TicketId":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","UserId":42,"ResourceType":"image","Format":"webp","UploadedBytes":2097152,"SecureUrl":"https://res.cloudinary.com/qa-atelier/image/upload/v1/recipes/501.webp","CompletedAt":"2026-07-04T09:10:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `MediaUploadedEvent` đầy đủ dữ liệu (TicketId=aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee, ResourceType='image', UploadedBytes=2097152). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/MediaEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. SH-ENVELOPE-0027 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho MediaUploadedEvent [SH-ENVELOPE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0027 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho MediaUploadedEvent [SH-ENVELOPE-0027] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<MediaUploadedEvent>` (không bọc envelope) và consumer gọi `Deserialize<MediaUploadedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `MediaUploadedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<MediaUploadedEvent>(string)` và `Deserialize<MediaUploadedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `MediaUploadedEvent`: {"TicketId":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","UserId":42,"ResourceType":"image","Format":"webp","UploadedBytes":2097152,"SecureUrl":"https://res.cloudinary.com/qa-atelier/image/upload/v1/recipes/501.webp","CompletedAt":"2026-07-04T09:10:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<MediaUploadedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (TicketId=aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee, ResourceType='image', UploadedBytes=2097152). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/MediaEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. SH-ENVELOPE-0028 — Kiểm thử biên contract MediaUploadedEvent: Tệp video 4K dung lượng vượt biên `Int32.MaxValue` (`UploadedBytes = 5368709120L` ~ 5 GiB trên kiểu `long`) [SH-ENVELOPE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0028 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract MediaUploadedEvent: Tệp video 4K dung lượng vượt biên `Int32.MaxValue` (`UploadedBytes = 5368709120L` ~ 5 GiB trên kiểu `long`) [SH-ENVELOPE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `MediaUploadedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `MediaUploadedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"media.uploaded","schemaVersion":1,"payload":{"ticketId":"11111111-2222-4333-8444-555555555555","userId":7,"resourceType":"video","format":"mp4","uploadedBytes":5368709120,"secureUrl":"https://res.cloudinary.com/qa-atelier/video/upload/v1/masterclass.mp4","completedAt":"2026-07-04T10:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Kiểu `long UploadedBytes` giải tuần tự chuẩn giá trị 64-bit `5368709120L` và bảo toàn nguyên vẹn `SecureUrl` HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/MediaEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. SH-ENVELOPE-0029 — Giải tuần tự RecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0029 |
| 3 | **Tên kiểm thử** | Giải tuần tự RecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<RecipePublishedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `RecipePublishedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440008","eventType":"recipe.published","schemaVersion":1,"correlationId":"corr-qa-08","producer":"catalog-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"recipeId":501,"title":"Wagyu Pho Consommé","categoryName":"Soups","isFree":false,"contentType":"Article","authorId":12,"publishedAt":"2026-07-05T06:30:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `RecipePublishedEvent` khác null với giá trị khớp tuyệt đối (RecipeId=501, IsFree=false, ContentType='Article', AuthorId=12); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. SH-ENVELOPE-0030 — Giải tuần tự RecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0030 |
| 3 | **Tên kiểm thử** | Giải tuần tự RecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0030] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `RecipePublishedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440008","EventType":"recipe.published","SchemaVersion":1,"CorrelationId":"corr-pas-08","Producer":"catalog-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"RecipeId":501,"Title":"Wagyu Pho Consommé","CategoryName":"Soups","IsFree":false,"ContentType":"Article","AuthorId":12,"PublishedAt":"2026-07-05T06:30:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `RecipePublishedEvent` đầy đủ dữ liệu (RecipeId=501, IsFree=false, ContentType='Article', AuthorId=12). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. SH-ENVELOPE-0031 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipePublishedEvent [SH-ENVELOPE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0031 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho RecipePublishedEvent [SH-ENVELOPE-0031] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<RecipePublishedEvent>` (không bọc envelope) và consumer gọi `Deserialize<RecipePublishedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `RecipePublishedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<RecipePublishedEvent>(string)` và `Deserialize<RecipePublishedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `RecipePublishedEvent`: {"RecipeId":501,"Title":"Wagyu Pho Consommé","CategoryName":"Soups","IsFree":false,"ContentType":"Article","AuthorId":12,"PublishedAt":"2026-07-05T06:30:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<RecipePublishedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (RecipeId=501, IsFree=false, ContentType='Article', AuthorId=12). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. SH-ENVELOPE-0032 — Kiểm thử biên contract RecipePublishedEvent: Công thức miễn phí (`IsFree = true`) định dạng `Video` phục vụ lọc thông báo thành viên [SH-ENVELOPE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0032 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract RecipePublishedEvent: Công thức miễn phí (`IsFree = true`) định dạng `Video` phục vụ lọc thông báo thành viên [SH-ENVELOPE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `RecipePublishedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `RecipePublishedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"recipe.published","schemaVersion":1,"payload":{"recipeId":502,"title":"Nước Dùng Gà Trong","categoryName":"Stocks","isFree":true,"contentType":"Video","authorId":12,"publishedAt":"2026-07-05T07:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Cờ boolean `IsFree == true` và `ContentType == "Video"` ánh xạ chính xác không bị đảo giá trị mặc định `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. SH-ENVELOPE-0033 — Giải tuần tự ChefRecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0033 |
| 3 | **Tên kiểm thử** | Giải tuần tự ChefRecipePublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0033] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<ChefRecipePublishedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `ChefRecipePublishedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440009","eventType":"chef.recipe.published","schemaVersion":1,"correlationId":"corr-qa-09","producer":"catalog-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"recipeId":550,"title":"Lobster Bisque Sous-Vide","categoryName":"Seafood","chefName":"Chef James Thew","isFree":false,"contentType":"Liveshow","authorId":2,"publishedAt":"2026-07-06T19:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `ChefRecipePublishedEvent` khác null với giá trị khớp tuyệt đối (RecipeId=550, ChefName='Chef James Thew', IsFree=false, ContentType='Liveshow'); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. SH-ENVELOPE-0034 — Giải tuần tự ChefRecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0034 |
| 3 | **Tên kiểm thử** | Giải tuần tự ChefRecipePublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0034] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `ChefRecipePublishedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440009","EventType":"chef.recipe.published","SchemaVersion":1,"CorrelationId":"corr-pas-09","Producer":"catalog-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"RecipeId":550,"Title":"Lobster Bisque Sous-Vide","CategoryName":"Seafood","ChefName":"Chef James Thew","IsFree":false,"ContentType":"Liveshow","AuthorId":2,"PublishedAt":"2026-07-06T19:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `ChefRecipePublishedEvent` đầy đủ dữ liệu (RecipeId=550, ChefName='Chef James Thew', IsFree=false, ContentType='Liveshow'). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. SH-ENVELOPE-0035 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ChefRecipePublishedEvent [SH-ENVELOPE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0035 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho ChefRecipePublishedEvent [SH-ENVELOPE-0035] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<ChefRecipePublishedEvent>` (không bọc envelope) và consumer gọi `Deserialize<ChefRecipePublishedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `ChefRecipePublishedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<ChefRecipePublishedEvent>(string)` và `Deserialize<ChefRecipePublishedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `ChefRecipePublishedEvent`: {"RecipeId":550,"Title":"Lobster Bisque Sous-Vide","CategoryName":"Seafood","ChefName":"Chef James Thew","IsFree":false,"ContentType":"Liveshow","AuthorId":2,"PublishedAt":"2026-07-06T19:00:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<ChefRecipePublishedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (RecipeId=550, ChefName='Chef James Thew', IsFree=false, ContentType='Liveshow'). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. SH-ENVELOPE-0036 — Kiểm thử biên contract ChefRecipePublishedEvent: Sự kiện VIP Pub/Sub của Chef có tên đầu bếp dấu tiếng Việt phức hợp (`ChefName = "Đầu bếp Nguyễn Hải Đăng"`) [SH-ENVELOPE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0036 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract ChefRecipePublishedEvent: Sự kiện VIP Pub/Sub của Chef có tên đầu bếp dấu tiếng Việt phức hợp (`ChefName = "Đầu bếp Nguyễn Hải Đăng"`) [SH-ENVELOPE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `ChefRecipePublishedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `ChefRecipePublishedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"chef.recipe.published","schemaVersion":1,"payload":{"recipeId":551,"title":"Bò Nướng Ống Tre","categoryName":"Grill","chefName":"Đầu bếp Nguyễn Hải Đăng","isFree":false,"contentType":"Talkshow","authorId":9,"publishedAt":"2026-07-06T20:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Giải tuần tự giữ đúng chuỗi UTF-8 `ChefName` và `ContentType == "Talkshow"` cho hàng đợi VIP web/email/audit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. SH-ENVELOPE-0037 — Giải tuần tự TipPublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0037 |
| 3 | **Tên kiểm thử** | Giải tuần tự TipPublishedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<TipPublishedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `TipPublishedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440010","eventType":"tip.published","schemaVersion":1,"correlationId":"corr-qa-10","producer":"catalog-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"tipId":801,"title":"Cách giữ màu xanh rau chần bằng nước đá muối","isFree":true,"authorId":15,"publishedAt":"2026-07-07T08:15:00Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `TipPublishedEvent` khác null với giá trị khớp tuyệt đối (TipId=801, IsFree=true, AuthorId=15); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. SH-ENVELOPE-0038 — Giải tuần tự TipPublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0038 |
| 3 | **Tên kiểm thử** | Giải tuần tự TipPublishedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0038] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `TipPublishedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440010","EventType":"tip.published","SchemaVersion":1,"CorrelationId":"corr-pas-10","Producer":"catalog-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"TipId":801,"Title":"Cách giữ màu xanh rau chần bằng nước đá muối","IsFree":true,"AuthorId":15,"PublishedAt":"2026-07-07T08:15:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `TipPublishedEvent` đầy đủ dữ liệu (TipId=801, IsFree=true, AuthorId=15). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. SH-ENVELOPE-0039 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho TipPublishedEvent [SH-ENVELOPE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0039 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho TipPublishedEvent [SH-ENVELOPE-0039] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<TipPublishedEvent>` (không bọc envelope) và consumer gọi `Deserialize<TipPublishedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `TipPublishedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<TipPublishedEvent>(string)` và `Deserialize<TipPublishedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `TipPublishedEvent`: {"TipId":801,"Title":"Cách giữ màu xanh rau chần bằng nước đá muối","IsFree":true,"AuthorId":15,"PublishedAt":"2026-07-07T08:15:00Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<TipPublishedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (TipId=801, IsFree=true, AuthorId=15). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. SH-ENVELOPE-0040 — Kiểm thử biên contract TipPublishedEvent: Mẹo trả phí dành riêng hội viên (`IsFree = false`) với `TipId` biên lớn [SH-ENVELOPE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0040 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract TipPublishedEvent: Mẹo trả phí dành riêng hội viên (`IsFree = false`) với `TipId` biên lớn [SH-ENVELOPE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `TipPublishedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `TipPublishedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"tip.published","schemaVersion":1,"payload":{"tipId":999999,"title":"Nhũ hóa bơ lạnh Monte au Beurre không tách béo","isFree":false,"authorId":1,"publishedAt":"2026-07-07T09:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Record `TipPublishedEvent` nhận đúng `TipId == 999999`, `IsFree == false`, `AuthorId == 1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/RecipeEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. SH-ENVELOPE-0041 — Giải tuần tự SubscriptionActivatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0041 |
| 3 | **Tên kiểm thử** | Giải tuần tự SubscriptionActivatedEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<SubscriptionActivatedEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `SubscriptionActivatedEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440011","eventType":"subscription.activated","schemaVersion":1,"correlationId":"corr-qa-11","producer":"billing-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"userId":42,"email":"member42@qa.test","planType":"ANNUAL","amount":100.00,"startDate":"2026-07-01T00:00:00Z","endDate":"2027-07-01T00:00:00Z","timestamp":"2026-07-01T00:00:02Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `SubscriptionActivatedEvent` khác null với giá trị khớp tuyệt đối (UserId=42, PlanType='ANNUAL', Amount=100.00m, EndDate=2027-07-01T00:00:00Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. SH-ENVELOPE-0042 — Giải tuần tự SubscriptionActivatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0042 |
| 3 | **Tên kiểm thử** | Giải tuần tự SubscriptionActivatedEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0042] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `SubscriptionActivatedEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440011","EventType":"subscription.activated","SchemaVersion":1,"CorrelationId":"corr-pas-11","Producer":"billing-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"UserId":42,"Email":"member42@qa.test","PlanType":"ANNUAL","Amount":100.00,"StartDate":"2026-07-01T00:00:00Z","EndDate":"2027-07-01T00:00:00Z","Timestamp":"2026-07-01T00:00:02Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `SubscriptionActivatedEvent` đầy đủ dữ liệu (UserId=42, PlanType='ANNUAL', Amount=100.00m, EndDate=2027-07-01T00:00:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. SH-ENVELOPE-0043 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionActivatedEvent [SH-ENVELOPE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0043 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionActivatedEvent [SH-ENVELOPE-0043] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<SubscriptionActivatedEvent>` (không bọc envelope) và consumer gọi `Deserialize<SubscriptionActivatedEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `SubscriptionActivatedEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<SubscriptionActivatedEvent>(string)` và `Deserialize<SubscriptionActivatedEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `SubscriptionActivatedEvent`: {"UserId":42,"Email":"member42@qa.test","PlanType":"ANNUAL","Amount":100.00,"StartDate":"2026-07-01T00:00:00Z","EndDate":"2027-07-01T00:00:00Z","Timestamp":"2026-07-01T00:00:02Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<SubscriptionActivatedEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (UserId=42, PlanType='ANNUAL', Amount=100.00m, EndDate=2027-07-01T00:00:00Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. SH-ENVELOPE-0044 — Kiểm thử biên contract SubscriptionActivatedEvent: Độ chính xác tiền tệ `decimal Amount = 10.00m` cho gói `MONTHLY` 30 ngày không sai số dấu phẩy động [SH-ENVELOPE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0044 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract SubscriptionActivatedEvent: Độ chính xác tiền tệ `decimal Amount = 10.00m` cho gói `MONTHLY` 30 ngày không sai số dấu phẩy động [SH-ENVELOPE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `SubscriptionActivatedEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `SubscriptionActivatedEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"subscription.activated","schemaVersion":1,"payload":{"userId":43,"email":"monthly43@qa.test","planType":"MONTHLY","amount":10.00,"startDate":"2026-07-01T00:00:00Z","endDate":"2026-07-31T00:00:00Z","timestamp":"2026-07-01T00:00:01Z"}} |
| 8 | **Kết quả mong đợi** | Thuộc tính `decimal Amount` bằng chính xác `10.00m` (`decimal.Equals(result.Amount, 10.00m) == true`), đồng bộ quyền lợi sang Identity & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. SH-ENVELOPE-0045 — Giải tuần tự SubscriptionExpiredEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0045 |
| 3 | **Tên kiểm thử** | Giải tuần tự SubscriptionExpiredEvent từ envelope camelCase `payload` qua ReadOnlySpan<byte> [SH-ENVELOPE-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(ReadOnlySpan<byte>)` bóc đúng trường `payload` (camelCase) từ byte UTF-8 của RabbitMQ delivery. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Mã hóa chuỗi JSON `IntegrationEventEnvelope<SubscriptionExpiredEvent>` chuẩn camelCase sang mảng byte UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(utf8Bytes.AsSpan())`. 3) Đối chiếu toàn bộ thuộc tính trên đối tượng `SubscriptionExpiredEvent` trả về với dữ liệu gốc trong `payload`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440012","eventType":"subscription.expired","schemaVersion":1,"correlationId":"corr-qa-12","producer":"billing-service","occurredAtUtc":"2026-07-01T10:00:00Z","payload":{"userId":42,"email":"member42@qa.test","expiredAt":"2027-07-01T00:00:05Z"}} |
| 8 | **Kết quả mong đợi** | Trả về thực thể `SubscriptionExpiredEvent` khác null với giá trị khớp tuyệt đối (UserId=42, Email='member42@qa.test', ExpiredAt=2027-07-01T00:00:05Z); metadata ngoài envelope không làm sai lệch payload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. SH-ENVELOPE-0046 — Giải tuần tự SubscriptionExpiredEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0046 |
| 3 | **Tên kiểm thử** | Giải tuần tự SubscriptionExpiredEvent từ envelope PascalCase `Payload` qua chuỗi JSON [SH-ENVELOPE-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh nhánh `else if (root.TryGetProperty("Payload", ...))` trong `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(string)` khi producer serialize bằng cấu hình mặc định của `System.Text.Json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị JSON envelope sử dụng khóa hoa chữ đầu `Payload` và tên thuộc tính PascalCase cho `SubscriptionExpiredEvent`. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(jsonString)`. 3) Kiểm tra các thuộc tính của record sau khi bóc lớp vỏ envelope. |
| 7 | **Dữ liệu để kiểm thử** | {"EventId":"660e8400-e29b-41d4-a716-446655440012","EventType":"subscription.expired","SchemaVersion":1,"CorrelationId":"corr-pas-12","Producer":"billing-service","OccurredAtUtc":"2026-07-01T10:00:00Z","Payload":{"UserId":42,"Email":"member42@qa.test","ExpiredAt":"2027-07-01T00:00:05Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("Payload")` khớp thành công và trả về `SubscriptionExpiredEvent` đầy đủ dữ liệu (UserId=42, Email='member42@qa.test', ExpiredAt=2027-07-01T00:00:05Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. SH-ENVELOPE-0047 — Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionExpiredEvent [SH-ENVELOPE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0047 |
| 3 | **Tên kiểm thử** | Round-trip `SerializePayload` và `Deserialize` trực tiếp (legacy root DTO) cho SubscriptionExpiredEvent [SH-ENVELOPE-0047] |
| 4 | **Mô tả kiểm thử** | Đảm bảo tính tương thích ngược khi `RabbitMqOutboxPublisherBase` lưu chuỗi từ `IntegrationEventSerializer.SerializePayload<SubscriptionExpiredEvent>` (không bọc envelope) và consumer gọi `Deserialize<SubscriptionExpiredEvent>`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo record `SubscriptionExpiredEvent` hợp lệ trong bộ nhớ và gọi `IntegrationEventSerializer.SerializePayload(instance)`. 2) Truyền chuỗi JSON vừa sinh vào cả `Deserialize<SubscriptionExpiredEvent>(string)` và `Deserialize<SubscriptionExpiredEvent>(Encoding.UTF8.GetBytes(json).AsSpan())`. 3) So sánh bằng toán tử `==` (record value equality) giữa bản gốc và 2 bản giải tuần tự. |
| 7 | **Dữ liệu để kiểm thử** | Direct root JSON `SubscriptionExpiredEvent`: {"UserId":42,"Email":"member42@qa.test","ExpiredAt":"2027-07-01T00:00:05Z"} |
| 8 | **Kết quả mong đợi** | Cả hai overload `Deserialize<SubscriptionExpiredEvent>` nhận diện không có khóa `payload`/`Payload`, giải tuần tự thẳng từ root JSON và bằng tuyệt đối bản gốc (UserId=42, Email='member42@qa.test', ExpiredAt=2027-07-01T00:00:05Z). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. SH-ENVELOPE-0048 — Kiểm thử biên contract SubscriptionExpiredEvent: Email hội viên chứa dấu cộng sub-addressing (`user+vip@atelier.example.test`) khi hết hạn gói [SH-ENVELOPE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0048 |
| 3 | **Tên kiểm thử** | Kiểm thử biên contract SubscriptionExpiredEvent: Email hội viên chứa dấu cộng sub-addressing (`user+vip@atelier.example.test`) khi hết hạn gói [SH-ENVELOPE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc nullable, kiểu số lớn, chính xác tiền tệ hoặc chống rò rỉ PII đặc thù của `SubscriptionExpiredEvent` khi đi qua `IntegrationEventSerializer`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đóng gói payload biên của `SubscriptionExpiredEvent` vào envelope `payload` và mã hóa UTF-8. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(bytes.AsSpan())`. 3) Kiểm chứng từng trường nullable/optional/decimal/string theo đặc tả contract. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"subscription.expired","schemaVersion":1,"payload":{"userId":108,"email":"user+vip@atelier.example.test","expiredAt":"2026-12-31T23:59:59Z"}} |
| 8 | **Kết quả mong đợi** | Giải tuần tự giữ nguyên ký tự `+` trong `Email` (không bị biến thành khoảng trắng URL-form) và `ExpiredAt` chuẩn UTC. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. SH-ENVELOPE-0049 — Envelope có `"payload": null` ném `JsonException` tường minh [SH-ENVELOPE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0049 |
| 3 | **Tên kiểm thử** | Envelope có `"payload": null` ném `JsonException` tường minh [SH-ENVELOPE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `{"eventId":"550e8400-e29b-41d4-a716-446655440099","eventType":"recipe.published","payload":null}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventId":"550e8400-e29b-41d4-a716-446655440099","eventType":"recipe.published","payload":null} |
| 8 | **Kết quả mong đợi** | Ném `System.Text.Json.JsonException` với thông điệp `"Could not deserialize enveloped RecipePublishedEvent."`; không bao giờ trả về `null` làm sập consumer handler. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. SH-ENVELOPE-0050 — Envelope PascalCase có `"Payload": null` trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0050 |
| 3 | **Tên kiểm thử** | Envelope PascalCase có `"Payload": null` trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"EventType":"subscription.activated","SchemaVersion":1,"Payload":null}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"EventType":"subscription.activated","SchemaVersion":1,"Payload":null} |
| 8 | **Kết quả mong đợi** | Ném `JsonException` với thông điệp `"Could not deserialize enveloped SubscriptionActivatedEvent."`; `DeliveryRetryPolicy.CanRetry` sẽ trả `false` để chuyển thẳng sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. SH-ENVELOPE-0051 — Chuỗi JSON gốc là literal `"null"` ném `JsonException` [SH-ENVELOPE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0051 |
| 3 | **Tên kiểm thử** | Chuỗi JSON gốc là literal `"null"` ném `JsonException` [SH-ENVELOPE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `null`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | null |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse` cho `RootElement.ValueKind == Null`, rơi xuống `JsonSerializer.Deserialize` trả `null` và toán tử `?? throw new JsonException("Could not deserialize TipPublishedEvent integration event.")` kích hoạt đúng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. SH-ENVELOPE-0052 — Chuỗi JSON rỗng `""` ném `JsonException` [SH-ENVELOPE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0052 |
| 3 | **Tên kiểm thử** | Chuỗi JSON rỗng `""` ném `JsonException` [SH-ENVELOPE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `json = "" (string.Empty, độ dài 0)`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | json = "" (string.Empty, độ dài 0) |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse("")` ném `JsonException` ngay tại bước phân tích cú pháp, ngăn dữ liệu rỗng đi vào luồng nghiệp vụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. SH-ENVELOPE-0053 — Chuỗi chỉ gồm khoảng trắng `"   \r\n\t "` ném `JsonException` [SH-ENVELOPE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0053 |
| 3 | **Tên kiểm thử** | Chuỗi chỉ gồm khoảng trắng `"   \r\n\t "` ném `JsonException` [SH-ENVELOPE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `json = "   \r\n\t " (chỉ gồm space, CR, LF, tab)`. 2) Thực thi `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | json = "   \r\n\t " (chỉ gồm space, CR, LF, tab) |
| 8 | **Kết quả mong đợi** | Ném `JsonException` do không có token JSON gốc hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. SH-ENVELOPE-0054 — Span byte rỗng `ReadOnlySpan<byte>.Empty` ném `JsonException` [SH-ENVELOPE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0054 |
| 3 | **Tên kiểm thử** | Span byte rỗng `ReadOnlySpan<byte>.Empty` ném `JsonException` [SH-ENVELOPE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>` đối với đầu vào lỗi (empty_bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `empty_bytes`: `<empty byte[0]>`. 2) Thực thi `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | <empty byte[0]> |
| 8 | **Kết quả mong đợi** | `Deserialize<MediaUploadedEvent>(ReadOnlySpan<byte>.Empty)` ném `JsonException`, không ném `IndexOutOfRangeException` hay `AccessViolationException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. SH-ENVELOPE-0055 — JSON bị cắt cụt giữa chừng (`{"payload":{"recipeId":501`) ném `JsonException` [SH-ENVELOPE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0055 |
| 3 | **Tên kiểm thử** | JSON bị cắt cụt giữa chừng (`{"payload":{"recipeId":501`) ném `JsonException` [SH-ENVELOPE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"payload":{"recipeId":501`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"recipeId":501 |
| 8 | **Kết quả mong đợi** | Ném `JsonReaderException` (kế thừa `JsonException`), đảm bảo `exception is JsonException` trong `DeliveryRetryPolicy.CanRetry` nhận diện là poison message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. SH-ENVELOPE-0056 — JSON hợp lệ nhưng thừa rác ký tự phía sau (`{"recipeId":501}GARBAGE`) ném `JsonException` [SH-ENVELOPE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0056 |
| 3 | **Tên kiểm thử** | JSON hợp lệ nhưng thừa rác ký tự phía sau (`{"recipeId":501}GARBAGE`) ném `JsonException` [SH-ENVELOPE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `{"recipeId":501}GARBAGE`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"recipeId":501}GARBAGE |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse` từ chối dữ liệu thừa sau dấu đóng ngoặc nhọn gốc và ném `JsonException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. SH-ENVELOPE-0057 — Root JSON là mảng `[{"recipeId":501}]` thay vì Object ném `JsonException` [SH-ENVELOPE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0057 |
| 3 | **Tên kiểm thử** | Root JSON là mảng `[{"recipeId":501}]` thay vì Object ném `JsonException` [SH-ENVELOPE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `[{"recipeId":501}]`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | [{"recipeId":501}] |
| 8 | **Kết quả mong đợi** | `root.ValueKind` là `Array` (không phải `Object`), chuyển xuống `JsonSerializer.Deserialize<RecipePublishedEvent>` và ném `JsonException` do không thể ánh xạ mảng sang record đơn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. SH-ENVELOPE-0058 — Root JSON là kiểu nguyên thủy số hoặc boolean (`12345`) ném `JsonException` [SH-ENVELOPE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0058 |
| 3 | **Tên kiểm thử** | Root JSON là kiểu nguyên thủy số hoặc boolean (`12345`) ném `JsonException` [SH-ENVELOPE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `12345`. 2) Thực thi `IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | 12345 |
| 8 | **Kết quả mong đợi** | Ném `JsonException` khi cố ánh xạ token `Number` sang record `FeedbackDeletedEvent`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. SH-ENVELOPE-0059 — Trường `payload` chứa chuỗi nguyên thủy thay vì JSON Object (`{"payload":"invalid"}`) ném `JsonException` [SH-ENVELOPE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0059 |
| 3 | **Tên kiểm thử** | Trường `payload` chứa chuỗi nguyên thủy thay vì JSON Object (`{"payload":"invalid"}`) ném `JsonException` [SH-ENVELOPE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"eventType":"tip.published","payload":"invalid"}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"eventType":"tip.published","payload":"invalid"} |
| 8 | **Kết quả mong đợi** | `payload.GetRawText()` trả về `"\"invalid\""` và `JsonSerializer.Deserialize<TipPublishedEvent>` ném `JsonException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. SH-ENVELOPE-0060 — Sai kiểu dữ liệu trường số `recipeId` truyền chuỗi chữ (`"recipeId":"five"`) ném `JsonException` [SH-ENVELOPE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0060 |
| 3 | **Tên kiểm thử** | Sai kiểu dữ liệu trường số `recipeId` truyền chuỗi chữ (`"recipeId":"five"`) ném `JsonException` [SH-ENVELOPE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `{"payload":{"recipeId":"five","title":"Pho","categoryName":"Soup","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"recipeId":"five","title":"Pho","categoryName":"Soup","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Do `JsonOptions` không bật `JsonNumberHandling.AllowReadingFromString`, bộ giải tuần tự từ chối nghiêm ngặt và ném `JsonException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. SH-ENVELOPE-0061 — Định dạng `Guid` sai trong `MediaUploadedEvent.TicketId` (`"not-a-guid"`) ném `JsonException` [SH-ENVELOPE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0061 |
| 3 | **Tên kiểm thử** | Định dạng `Guid` sai trong `MediaUploadedEvent.TicketId` (`"not-a-guid"`) ném `JsonException` [SH-ENVELOPE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"payload":{"ticketId":"not-a-guid","userId":1,"resourceType":"image","format":"webp","uploadedBytes":100,"secureUrl":"https://qa.test/a.webp","completedAt":"2026-07-01T00:00:00Z"}}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"ticketId":"not-a-guid","userId":1,"resourceType":"image","format":"webp","uploadedBytes":100,"secureUrl":"https://qa.test/a.webp","completedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Ném `JsonException` tại converter của `System.Guid`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. SH-ENVELOPE-0062 — Định dạng ngày tháng `DateTime` phi chuẩn ISO-8601 (`"31/02/2026"`) ném `JsonException` [SH-ENVELOPE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0062 |
| 3 | **Tên kiểm thử** | Định dạng ngày tháng `DateTime` phi chuẩn ISO-8601 (`"31/02/2026"`) ném `JsonException` [SH-ENVELOPE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `{"payload":{"userId":42,"email":"a@qa.test","expiredAt":"31/02/2026"}}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"userId":42,"email":"a@qa.test","expiredAt":"31/02/2026"}} |
| 8 | **Kết quả mong đợi** | Ném `JsonException` do ngày không hợp lệ chuẩn ISO-8601. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. SH-ENVELOPE-0063 — Tràn số nguyên 32-bit trên `int RecipeId` (`9999999999999`) ném `JsonException` [SH-ENVELOPE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0063 |
| 3 | **Tên kiểm thử** | Tràn số nguyên 32-bit trên `int RecipeId` (`9999999999999`) ném `JsonException` [SH-ENVELOPE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"payload":{"recipeId":9999999999999,"title":"Overflow","categoryName":"Soup","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"recipeId":9999999999999,"title":"Overflow","categoryName":"Soup","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Ném `JsonException` do giá trị vượt `Int32.MaxValue` (`2147483647`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. SH-ENVELOPE-0064 — Dãy byte UTF-8 hỏng (`0xFF, 0xFE` giữa chuỗi JSON) trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0064 |
| 3 | **Tên kiểm thử** | Dãy byte UTF-8 hỏng (`0xFF, 0xFE` giữa chuỗi JSON) trên `ReadOnlySpan<byte>` ném `JsonException` [SH-ENVELOPE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (invalid_utf8) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `invalid_utf8`: `Bytes: 7B 22 74 69 70 49 64 22 3A 31 2C 22 74 69 74 6C 65 22 3A 22 FF FE 22 7D`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | Bytes: 7B 22 74 69 70 49 64 22 3A 31 2C 22 74 69 74 6C 65 22 3A 22 FF FE 22 7D |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse` phát hiện chuỗi byte UTF-8 bất hợp lệ và ném `JsonReaderException` (`JsonException`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. SH-ENVELOPE-0065 — Kiểm toán tiền tố UTF-8 BOM (`EF BB BF`) đứng đầu `ReadOnlySpan<byte>` từ producer ngoài [SH-ENVELOPE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0065 |
| 3 | **Tên kiểm thử** | Kiểm toán tiền tố UTF-8 BOM (`EF BB BF`) đứng đầu `ReadOnlySpan<byte>` từ producer ngoài [SH-ENVELOPE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (bom_utf8) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bom_utf8`: `Bytes: EF BB BF + UTF8('{"tipId":801,"title":"Salt","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}')`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | Bytes: EF BB BF + UTF8('{"tipId":801,"title":"Salt","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}') |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse(ReadOnlySpan<byte>)` của .NET từ chối byte `0xEF` đầu luồng và ném `JsonException`, xác nhận producer bắt buộc dùng UTF-8 không BOM (`Encoding.UTF8.GetBytes`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. SH-ENVELOPE-0066 — Chống DoS JSON lồng nhau vượt quá độ sâu mặc định 64 cấp (`MaxDepth = 64`) [SH-ENVELOPE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0066 |
| 3 | **Tên kiểm thử** | Chống DoS JSON lồng nhau vượt quá độ sâu mặc định 64 cấp (`MaxDepth = 64`) [SH-ENVELOPE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` đối với đầu vào lỗi (bytes) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `bytes`: `{"payload":{"recipeId":501},"extra":{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{"leaf":1}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"recipeId":501},"extra":{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{{"leaf":1}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}}} |
| 8 | **Kết quả mong đợi** | `JsonDocument.Parse` chặn ngay ở độ sâu > 64 và ném `JsonException`, bảo vệ worker không bị tràn stack. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. SH-ENVELOPE-0067 — JSON chứa chú thích kiểu C (`/* comment */ {"tipId": 1}`) bị từ chối mặc định [SH-ENVELOPE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0067 |
| 3 | **Tên kiểm thử** | JSON chứa chú thích kiểu C (`/* comment */ {"tipId": 1}`) bị từ chối mặc định [SH-ENVELOPE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `/* comment */ {"tipId":1,"title":"A","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | /* comment */ {"tipId":1,"title":"A","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"} |
| 8 | **Kết quả mong đợi** | Do `ReadCommentHandling.Disallow` là mặc định, serializer ném `JsonException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. SH-ENVELOPE-0068 — JSON có dấu phẩy thừa cuối object (`{"tipId":1,}`) bị từ chối mặc định [SH-ENVELOPE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0068 |
| 3 | **Tên kiểm thử** | JSON có dấu phẩy thừa cuối object (`{"tipId":1,}`) bị từ chối mặc định [SH-ENVELOPE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng ném `JsonException` của `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` đối với đầu vào lỗi (string) để tích hợp đúng với `DeliveryRetryPolicy.CanRetry`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu đầu vào lỗi ở chế độ `string`: `{"tipId":1,}`. 2) Thực thi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(...)` trong khối `Assert.ThrowsAny<JsonException>`. 3) Kiểm tra kiểu ngoại lệ ném ra với `DeliveryRetryPolicy.CanRetry(ex, 0)`. |
| 7 | **Dữ liệu để kiểm thử** | {"tipId":1,} |
| 8 | **Kết quả mong đợi** | Do `AllowTrailingCommas = false` mặc định, serializer ném `JsonException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs; shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. SH-ENVELOPE-0069 — Kiểm toán Senior QA: Khóa envelope viết hoa toàn bộ `"PAYLOAD"` không khớp `TryGetProperty` phân biệt hoa-thường [SH-ENVELOPE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0069 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: Khóa envelope viết hoa toàn bộ `"PAYLOAD"` không khớp `TryGetProperty` phân biệt hoa-thường [SH-ENVELOPE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hành vi thực tế của `root.TryGetProperty("payload", ...)` và `root.TryGetProperty("Payload", ...)`: vì `JsonElement.TryGetProperty` so khớp phân biệt chữ hoa/thường (case-sensitive), khóa `"PAYLOAD"` trượt cả 2 nhánh và rơi xuống deserialize từ root! |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo JSON envelope có khóa viết hoa toàn bộ `{"EventType":"recipe.published","PAYLOAD":{"recipeId":501,"title":"Pho","categoryName":"Soups","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}}`. 2) Gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(json)`. 3) Quan sát giá trị `RecipeId`, `Title`, `AuthorId` của đối tượng trả về. |
| 7 | **Dữ liệu để kiểm thử** | {"EventType":"recipe.published","PAYLOAD":{"recipeId":501,"title":"Pho","categoryName":"Soups","isFree":true,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Hàm không ném lỗi nhưng trả về `RecipePublishedEvent` rỗng (`RecipeId == 0`, `Title == null`) do rơi xuống deserialize ở root JSON. Ghi nhận khuyến nghị cải tiến dùng vòng lặp `EnumerateObject()` so sánh `StringComparison.OrdinalIgnoreCase` cho khóa `payload`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Phát hiện kiểm toán mã nguồn dòng 34 & 42 `IntegrationEventEnvelope.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. SH-ENVELOPE-0070 — Kiểm toán khóa envelope pha trộn hoa-thường `"pAyLoAd"` rơi xuống nhánh legacy root [SH-ENVELOPE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0070 |
| 3 | **Tên kiểm thử** | Kiểm toán khóa envelope pha trộn hoa-thường `"pAyLoAd"` rơi xuống nhánh legacy root [SH-ENVELOPE-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh nhất quán hiện tượng trượt `TryGetProperty` với biến thể chữ hoa/thường bất kỳ ngoài `"payload"` và `"Payload"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Truyền chuỗi `{"pAyLoAd":{"tipId":801,"title":"Knife","isFree":true,"authorId":3,"publishedAt":"2026-07-01T00:00:00Z"}}` vào `Deserialize<TipPublishedEvent>(string)`. 2) Kiểm tra `TipId` và `Title` trên kết quả. |
| 7 | **Dữ liệu để kiểm thử** | {"pAyLoAd":{"tipId":801,"title":"Knife","isFree":true,"authorId":3,"publishedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Theo mã nguồn hiện hành, cả hai `TryGetProperty` đều trả `false` và đối tượng trả về có `TipId == 0`; ghi nhận cùng khuyến nghị chuẩn hóa tra cứu khóa không phân biệt hoa-thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Đối chiếu hành vi thực tế dòng 34-48 `IntegrationEventEnvelope.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. SH-ENVELOPE-0071 — Ưu tiên khóa `"payload"` (camelCase) khi một JSON Object chứa đồng thời cả `"payload"` và `"Payload"` [SH-ENVELOPE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0071 |
| 3 | **Tên kiểm thử** | Ưu tiên khóa `"payload"` (camelCase) khi một JSON Object chứa đồng thời cả `"payload"` và `"Payload"` [SH-ENVELOPE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra thứ tự `if (TryGetProperty("payload"))` đứng trước `else if (TryGetProperty("Payload"))`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo JSON chứa cả `"payload":{"tipId":111,...}` và `"Payload":{"TipId":222,...}`. 2) Gọi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>(json)`. 3) Kiểm tra `TipId` được chọn. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"tipId":111,"title":"First","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"},"Payload":{"TipId":222,"Title":"Second","IsFree":false,"AuthorId":2,"PublishedAt":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Nhánh `if` đầu tiên thắng, trả về `TipId == 111` và `Title == "First"` một cách tất định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. SH-ENVELOPE-0072 — Xử lý khóa `"payload"` bị trùng lặp hai lần trong cùng object JSON (ngữ nghĩa last-wins của `JsonElement`) [SH-ENVELOPE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0072 |
| 3 | **Tên kiểm thử** | Xử lý khóa `"payload"` bị trùng lặp hai lần trong cùng object JSON (ngữ nghĩa last-wins của `JsonElement`) [SH-ENVELOPE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `JsonDocument` khi chuỗi JSON thô có 2 thuộc tính trùng tên `"payload"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Truyền JSON `{"payload":{"tipId":10,"title":"Old","isFree":true,"authorId":1,"publishedAt":"2026-07-01T00:00:00Z"},"payload":{"tipId":20,"title":"New","isFree":false,"authorId":2,"publishedAt":"2026-07-01T00:00:00Z"}}`. 2) Gọi `Deserialize<TipPublishedEvent>(string)`. |
| 7 | **Dữ liệu để kiểm thử** | Duplicate `"payload"` keys (`tipId: 10` rồi `tipId: 20`) |
| 8 | **Kết quả mong đợi** | `TryGetProperty` của `System.Text.Json` lấy thuộc tính xuất hiện sau cùng (`TipId == 20`, `Title == "New"`) mà không gây crash. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. SH-ENVELOPE-0073 — Tương thích tiến (Forward Compatibility) khi `SchemaVersion = 2` bổ sung trường lạ ở cả envelope và `payload` [SH-ENVELOPE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0073 |
| 3 | **Tên kiểm thử** | Tương thích tiến (Forward Compatibility) khi `SchemaVersion = 2` bổ sung trường lạ ở cả envelope và `payload` [SH-ENVELOPE-0073] |
| 4 | **Mô tả kiểm thử** | Đảm bảo consumer hiện tại không bị gãy khi producer nâng cấp schema thêm thuộc tính mới chưa khai báo trong C# record. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo envelope có thêm `"schemaVersion":2`, `"traceParent":"00-abc-def-01"` và bên trong `payload` có thêm `"calories":650,"tags":["vip","wagyu"]`. 2) Gọi `Deserialize<RecipePublishedEvent>(bytes.AsSpan())`. |
| 7 | **Dữ liệu để kiểm thử** | {"schemaVersion":2,"traceParent":"00-abc-def-01","payload":{"recipeId":501,"title":"Wagyu","categoryName":"Beef","isFree":false,"contentType":"Article","authorId":1,"publishedAt":"2026-07-01T00:00:00Z","calories":650,"tags":["vip"]}} |
| 8 | **Kết quả mong đợi** | Các trường lạ được bỏ qua êm ái; `RecipePublishedEvent` vẫn được khôi phục đầy đủ các trường v1 (`RecipeId == 501`, `Title == "Wagyu"`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. SH-ENVELOPE-0074 — Bất biến và so sánh giá trị (Value Equality & `with` expression) của record `IntegrationEventEnvelope<T>` [SH-ENVELOPE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0074 |
| 3 | **Tên kiểm thử** | Bất biến và so sánh giá trị (Value Equality & `with` expression) của record `IntegrationEventEnvelope<T>` [SH-ENVELOPE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng đủ 7 thuộc tính positional của `public sealed record IntegrationEventEnvelope<T>(Guid EventId, string EventType, int SchemaVersion, string CorrelationId, string Producer, DateTime OccurredAtUtc, T Payload)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo hai thực thể `IntegrationEventEnvelope<TipPublishedEvent>` có cùng 7 giá trị. 2) Kiểm tra `env1 == env2`, `env1.GetHashCode() == env2.GetHashCode()`, deconstruct 7 biến và tạo bản sao bằng biểu thức `env1 with { SchemaVersion = 2 }`. |
| 7 | **Dữ liệu để kiểm thử** | EventId=Guid fixed, EventType='tip.published', SchemaVersion=1, CorrelationId='c-1', Producer='catalog', OccurredAtUtc=UTC, Payload=TipPublishedEvent(801) |
| 8 | **Kết quả mong đợi** | `env1 == env2` là `true`; bản sao `with` giữ nguyên 6 trường cũ, chỉ đổi `SchemaVersion == 2` và không làm biến đổi `env1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. SH-ENVELOPE-0075 — Kiểm toán định dạng đầu ra PascalCase của `IntegrationEventSerializer.SerializePayload<T>` [SH-ENVELOPE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0075 |
| 3 | **Tên kiểm thử** | Kiểm toán định dạng đầu ra PascalCase của `IntegrationEventSerializer.SerializePayload<T>` [SH-ENVELOPE-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh `SerializePayload` gọi `JsonSerializer.Serialize(payload)` với cấu hình mặc định (PascalCase, compact không xuống dòng). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `IntegrationEventSerializer.SerializePayload(new FeedbackDeletedEvent(701, 501, new DateTime(2026, 7, 2, 8, 0, 0, DateTimeKind.Utc)))`. 2) Kiểm tra chuỗi JSON đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | FeedbackDeletedEvent(701, 501, 2026-07-02T08:00:00Z) |
| 8 | **Kết quả mong đợi** | Chuỗi JSON trả về đúng `{"FeedbackId":701,"RecipeId":501,"DeletedAt":"2026-07-02T08:00:00Z"}` (khóa PascalCase, không thừa khoảng trắng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. SH-ENVELOPE-0076 — Bảo toàn ký tự Unicode tiếng Việt tổ hợp và ký hiệu ẩm thực qua `SerializePayload` -> `Deserialize` [SH-ENVELOPE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0076 |
| 3 | **Tên kiểm thử** | Bảo toàn ký tự Unicode tiếng Việt tổ hợp và ký hiệu ẩm thực qua `SerializePayload` -> `Deserialize` [SH-ENVELOPE-0076] |
| 4 | **Mô tả kiểm thử** | Đảm bảo quá trình escape Unicode mặc định của `System.Text.Json` khi serialize vẫn khôi phục nguyên bản 100% codepoint khi `Deserialize`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `RecipePublishedEvent` với `Title = "Phở Bò Wagyu Ủ Khô 85°C — Đặc Sản Hà Nội 🍜"`. 2) Tuần tự hóa qua `SerializePayload`, chuyển sang UTF-8 bytes và giải tuần tự qua `Deserialize<RecipePublishedEvent>(ReadOnlySpan<byte>)`. |
| 7 | **Dữ liệu để kiểm thử** | Title = "Phở Bò Wagyu Ủ Khô 85°C — Đặc Sản Hà Nội 🍜" |
| 8 | **Kết quả mong đợi** | Chuỗi `Title` sau giải tuần tự khớp từng codepoint UTF-16/UTF-8 với chuỗi gốc, không biến dạng emoji 4-byte hay dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. SH-ENVELOPE-0077 — Xử lý an toàn chuỗi chứa thẻ HTML/XSS sentinel (`<script>alert('qa')</script>`) trong payload [SH-ENVELOPE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0077 |
| 3 | **Tên kiểm thử** | Xử lý an toàn chuỗi chứa thẻ HTML/XSS sentinel (`<script>alert('qa')</script>`) trong payload [SH-ENVELOPE-0077] |
| 4 | **Mô tả kiểm thử** | Đảm bảo serializer escape ký tự `<`, `>`, `&`, `'` trong JSON wire format và khôi phục đúng chuỗi văn bản thuần mà không làm hỏng cấu trúc JSON. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `FeedbackSubmittedEvent` có `SenderName = "<script>alert('qa')&\"test\"</script>"`. 2) Gọi `SerializePayload` và kiểm tra chuỗi JSON đã escape `\u003C`, sau đó gọi `Deserialize<FeedbackSubmittedEvent>`. |
| 7 | **Dữ liệu để kiểm thử** | SenderName = "<script>alert('qa')&\"test\"</script>" |
| 8 | **Kết quả mong đợi** | JSON trung gian hợp lệ và an toàn khi nhúng log; `Deserialize` trả lại đúng chuỗi gốc không gãy dấu nháy kép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. SH-ENVELOPE-0078 — Cô lập bộ nhớ khi `Deserialize<T>(ReadOnlySpan<byte>)` đọc lát cắt `AsSpan(offset, length)` giữa mảng đệm lớn [SH-ENVELOPE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0078 |
| 3 | **Tên kiểm thử** | Cô lập bộ nhớ khi `Deserialize<T>(ReadOnlySpan<byte>)` đọc lát cắt `AsSpan(offset, length)` giữa mảng đệm lớn [SH-ENVELOPE-0078] |
| 4 | **Mô tả kiểm thử** | Đảm bảo parser chỉ đọc đúng vùng byte được cắt, không bị ảnh hưởng bởi byte rác nằm trước `offset` hoặc sau `offset + length`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo mảng byte kích thước 512, điền `0xFF` ở đầu `[0..31]` và cuối `[offset+len..511]`, chép JSON UTF-8 của `ContestVoteCastedEvent` vào giữa. 2) Gọi `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(buffer.AsSpan(32, jsonLen))`. |
| 7 | **Dữ liệu để kiểm thử** | Buffer 512 bytes: [32 bytes 0xFF] + UTF8(ContestVoteCastedEvent) + [trailing 0xFF] |
| 8 | **Kết quả mong đợi** | Giải tuần tự thành công chính xác `ContestId`, `EntryId`, `TotalVotes` mà không đọc lấn sang vùng `0xFF`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. SH-ENVELOPE-0079 — Không nhận nhầm chuỗi văn bản `"\"payload\":"` nằm bên trong giá trị string của legacy root DTO [SH-ENVELOPE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0079 |
| 3 | **Tên kiểm thử** | Không nhận nhầm chuỗi văn bản `"\"payload\":"` nằm bên trong giá trị string của legacy root DTO [SH-ENVELOPE-0079] |
| 4 | **Mô tả kiểm thử** | Chứng minh bộ phân tích dựa trên cây cú pháp `JsonDocument` ở cấp root chứ không quét chuỗi con/regex. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo JSON trực tiếp (không envelope) của `ContestCreatedEvent` trong đó `Description` chứa chuỗi `"Ví dụ JSON: {\"payload\": null}"`. 2) Gọi `Deserialize<ContestCreatedEvent>(json)`. |
| 7 | **Dữ liệu để kiểm thử** | Direct ContestCreatedEvent với Description = "Ví dụ JSON: {\"payload\": null}" |
| 8 | **Kết quả mong đợi** | Vì ở cấp root không có thuộc tính `payload`, parser giải tuần tự thẳng `ContestCreatedEvent` thành công và không bị kích hoạt nhầm lỗi `payload: null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. SH-ENVELOPE-0080 — Ba trạng thái của `ContestWinnerAnnouncedEvent.WinnerUserId`: số nguyên dương, `null` tường minh và vắng khóa JSON [SH-ENVELOPE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0080 |
| 3 | **Tên kiểm thử** | Ba trạng thái của `ContestWinnerAnnouncedEvent.WinnerUserId`: số nguyên dương, `null` tường minh và vắng khóa JSON [SH-ENVELOPE-0080] |
| 4 | **Mô tả kiểm thử** | Đối chiếu đầy đủ 3 biểu diễn JSON của tham số mặc định `int? WinnerUserId = null` ở cả chế độ envelope lẫn direct DTO. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chạy `Deserialize<ContestWinnerAnnouncedEvent>` lần lượt với 3 payload: `"winnerUserId": 42`, `"winnerUserId": null`, và không có khóa `winnerUserId`. 2) Kiểm tra giá trị `HasValue` và `Value` của `WinnerUserId`. |
| 7 | **Dữ liệu để kiểm thử** | Case 1: winnerUserId=42 \| Case 2: winnerUserId=null \| Case 3: winnerUserId omitted |
| 8 | **Kết quả mong đợi** | Case 1 trả `42`; Case 2 và Case 3 đều trả `null` đồng nhất trên cả envelope lẫn direct JSON. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. shared/JamesThew.Shared.Contracts/Events/ContestEvents.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. SH-ENVELOPE-0081 — Biên số thập phân tài chính `0.00m`, `0.01m` và `99999.99m` trên `SubscriptionActivatedEvent.Amount` [SH-ENVELOPE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0081 |
| 3 | **Tên kiểm thử** | Biên số thập phân tài chính `0.00m`, `0.01m` và `99999.99m` trên `SubscriptionActivatedEvent.Amount` [SH-ENVELOPE-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểu `decimal` không gặp sai số biểu diễn nhị phân IEEE-754 như `double` khi đi qua JSON. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Giải tuần tự 3 mẫu `SubscriptionActivatedEvent` có `"amount": 0.00`, `"amount": 0.01`, và `"amount": 99999.99`. 2) Kiểm tra phép so sánh chính xác `==` với hằng `0.00m`, `0.01m`, `99999.99m`. |
| 7 | **Dữ liệu để kiểm thử** | Amounts: 0.00, 0.01, 99999.99 |
| 8 | **Kết quả mong đợi** | Cả ba giá trị khớp tuyệt đối đến từng xu, không phát sinh `0.010000000000000002`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. shared/JamesThew.Shared.Contracts/Events/SubscriptionEvents.cs Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. SH-ENVELOPE-0082 — Bảo toàn `DateTimeKind.Utc` với hậu tố `Z` so với chuỗi có offset múi giờ `+07:00` [SH-ENVELOPE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0082 |
| 3 | **Tên kiểm thử** | Bảo toàn `DateTimeKind.Utc` với hậu tố `Z` so với chuỗi có offset múi giờ `+07:00` [SH-ENVELOPE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cách `System.Text.Json` giải mã mốc thời gian sự kiện để tránh lệch 7 giờ khi đồng bộ hạn gói hội viên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Giải tuần tự `SubscriptionExpiredEvent` với `"expiredAt":"2026-07-01T00:00:00Z"` và mẫu thứ hai `"expiredAt":"2026-07-01T07:00:00+07:00"`. 2) Kiểm tra `ExpiredAt.Kind` và `ExpiredAt.ToUniversalTime()`. |
| 7 | **Dữ liệu để kiểm thử** | Sample A: 2026-07-01T00:00:00Z \| Sample B: 2026-07-01T07:00:00+07:00 |
| 8 | **Kết quả mong đợi** | Sample A có `DateTimeKind.Utc`; cả hai mẫu khi quy về `.ToUniversalTime()` đều trỏ tới cùng thời điểm `2026-07-01T00:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. SH-ENVELOPE-0083 — Khớp tên thuộc tính bên trong `payload` không phân biệt hoa-thường (`RECIPEID`, `TITLE`, `ISFREE` viết hoa toàn bộ) [SH-ENVELOPE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0083 |
| 3 | **Tên kiểm thử** | Khớp tên thuộc tính bên trong `payload` không phân biệt hoa-thường (`RECIPEID`, `TITLE`, `ISFREE` viết hoa toàn bộ) [SH-ENVELOPE-0083] |
| 4 | **Mô tả kiểm thử** | Xác minh `JsonOptions.PropertyNameCaseInsensitive = true` có hiệu lực đầy đủ đối với các thuộc tính bên trong `payload` khi khóa vỏ là `"payload"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo JSON `{"payload":{"RECIPEID":501,"TITLE":"Soup","CATEGORYNAME":"Broth","ISFREE":true,"CONTENTTYPE":"Article","AUTHORID":5,"PUBLISHEDAT":"2026-07-01T00:00:00Z"}}`. 2) Gọi `Deserialize<RecipePublishedEvent>(string)`. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{"RECIPEID":501,"TITLE":"Soup","CATEGORYNAME":"Broth","ISFREE":true,"CONTENTTYPE":"Article","AUTHORID":5,"PUBLISHEDAT":"2026-07-01T00:00:00Z"}} |
| 8 | **Kết quả mong đợi** | Tất cả thuộc tính viết hoa toàn bộ bên trong `payload` đều được ánh xạ chính xác (`RecipeId == 501`, `IsFree == true`, `AuthorId == 5`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. SH-ENVELOPE-0084 — Kiểm toán hành vi object rỗng `{}` ở chế độ direct DTO không có `[JsonRequired]` [SH-ENVELOPE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0084 |
| 3 | **Tên kiểm thử** | Kiểm toán hành vi object rỗng `{}` ở chế độ direct DTO không có `[JsonRequired]` [SH-ENVELOPE-0084] |
| 4 | **Mô tả kiểm thử** | Ghi nhận hành vi thực tế của C# positional record khi nhận JSON `{}` (hợp lệ cú pháp nhưng thiếu toàn bộ trường). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>("{}")`. 2) Kiểm tra các trường `RecipeId`, `Title`, `IsFree`, `PublishedAt` trên kết quả. |
| 7 | **Dữ liệu để kiểm thử** | {} |
| 8 | **Kết quả mong đợi** | Trả về thực thể khác null với giá trị mặc định C# (`RecipeId == 0`, `Title == null`, `IsFree == false`, `PublishedAt == DateTime.MinValue`), nhắc nhở consumer handler phải kiểm tra `RecipeId > 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. SH-ENVELOPE-0085 — Envelope có `"payload": {}` (object rỗng khác `null`) không kích hoạt lỗi null-payload [SH-ENVELOPE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0085 |
| 3 | **Tên kiểm thử** | Envelope có `"payload": {}` (object rỗng khác `null`) không kích hoạt lỗi null-payload [SH-ENVELOPE-0085] |
| 4 | **Mô tả kiểm thử** | Phân biệt rõ `{"payload": null}` (ném `JsonException`) với `{"payload": {}}` (trả về record mặc định). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `IntegrationEventSerializer.Deserialize<TipPublishedEvent>("{\"payload\":{}}")`. 2) Kiểm tra đối tượng trả về. |
| 7 | **Dữ liệu để kiểm thử** | {"payload":{}} |
| 8 | **Kết quả mong đợi** | Không ném `JsonException`; trả về `TipPublishedEvent` có `TipId == 0`, `Title == null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. SH-ENVELOPE-0086 — Hiệu năng và toàn vẹn dữ liệu với payload kích thước lớn 64 KB (`ContestCreatedEvent.Description` dài) [SH-ENVELOPE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0086 |
| 3 | **Tên kiểm thử** | Hiệu năng và toàn vẹn dữ liệu với payload kích thước lớn 64 KB (`ContestCreatedEvent.Description` dài) [SH-ENVELOPE-0086] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `JsonDocument.Parse(ReadOnlySpan<byte>)` + `GetRawText()` xử lý mượt nội dung bài thi/mô tả lớn mà không cắt bớt chuỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo `ContestCreatedEvent` với `Description` dài 65.536 ký tự tiếng Việt, bọc trong `IntegrationEventEnvelope` và chuyển sang byte UTF-8. 2) Gọi `Deserialize<ContestCreatedEvent>(utf8Bytes.AsSpan())`. |
| 7 | **Dữ liệu để kiểm thử** | Envelope UTF-8 chứa ContestCreatedEvent với Description.Length == 65536 |
| 8 | **Kết quả mong đợi** | Giải tuần tự hoàn tất dưới 25ms, `result.Description.Length == 65536` và khớp 100% nội dung đầu-cuối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. SH-ENVELOPE-0087 — An toàn đa luồng (Thread-Safety) của `IntegrationEventSerializer.JsonOptions` tĩnh khi 32 tác vụ chạy song song [SH-ENVELOPE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0087 |
| 3 | **Tên kiểm thử** | An toàn đa luồng (Thread-Safety) của `IntegrationEventSerializer.JsonOptions` tĩnh khi 32 tác vụ chạy song song [SH-ENVELOPE-0087] |
| 4 | **Mô tả kiểm thử** | Đảm bảo instance tĩnh `JsonSerializerOptions JsonOptions` không gặp race condition khi nhiều consumer worker giải tuần tự đồng thời 12 loại sự kiện. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy 32 `Task.Run` song song, mỗi task lặp 100 lần gọi `SerializePayload` và `Deserialize` xoay vòng cả 12 kiểu sự kiện. 2) Thu thập toàn bộ kết quả và kiểm tra ngoại lệ hoặc sai lệch dữ liệu chéo luồng. |
| 7 | **Dữ liệu để kiểm thử** | 32 concurrent tasks x 100 iterations across 12 event DTO types (3.200 lượt gọi) |
| 8 | **Kết quả mong đợi** | 0 ngoại lệ, 100% kết quả khớp đúng ID và nội dung của từng task riêng biệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. SH-ENVELOPE-0088 — Tích hợp đầu-cuối: Producer tuần tự hóa nguyên khối `IntegrationEventEnvelope<T>` bằng `JsonSerializer.Serialize` mặc định [SH-ENVELOPE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0088 |
| 3 | **Tên kiểm thử** | Tích hợp đầu-cuối: Producer tuần tự hóa nguyên khối `IntegrationEventEnvelope<T>` bằng `JsonSerializer.Serialize` mặc định [SH-ENVELOPE-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng producer tạo `new IntegrationEventEnvelope<RecipePublishedEvent>(...)`, serialize mặc định (ra khóa `Payload`) và consumer gọi `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(bytes)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tạo `IntegrationEventEnvelope<RecipePublishedEvent>` đầy đủ 7 trường và gọi `JsonSerializer.SerializeToUtf8Bytes(envelope)`. 2) Đưa mảng byte thu được vào `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(bytes)`. |
| 7 | **Dữ liệu để kiểm thử** | JsonSerializer.SerializeToUtf8Bytes(new IntegrationEventEnvelope<RecipePublishedEvent>(...)) |
| 8 | **Kết quả mong đợi** | Consumer bóc đúng `RecipePublishedEvent` bên trong `Payload` với sự tương đương giá trị 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. SH-ENVELOPE-0089 — Tích hợp đầu-cuối: Producer tuần tự hóa `IntegrationEventEnvelope<T>` với `JsonSerializerDefaults.Web` (camelCase) [SH-ENVELOPE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0089 |
| 3 | **Tên kiểm thử** | Tích hợp đầu-cuối: Producer tuần tự hóa `IntegrationEventEnvelope<T>` với `JsonSerializerDefaults.Web` (camelCase) [SH-ENVELOPE-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng producer dùng Web options (ra khóa `payload` chữ thường) và consumer giải tuần tự bằng `IntegrationEventSerializer.Deserialize<T>(bytes)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Tuần tự hóa `IntegrationEventEnvelope<SubscriptionActivatedEvent>` bằng `new JsonSerializerOptions(JsonSerializerDefaults.Web)`. 2) Gọi `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(utf8Bytes)`. |
| 7 | **Dữ liệu để kiểm thử** | JsonSerializerDefaults.Web envelope -> SubscriptionActivatedEvent(UserId=42, PlanType='MONTHLY', Amount=10.00m) |
| 8 | **Kết quả mong đợi** | Nhánh `TryGetProperty("payload")` bóc chính xác `SubscriptionActivatedEvent` không mất bất kỳ trường nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. SH-ENVELOPE-0090 — Chốt chặn an toàn khi `SerializePayload<RecipePublishedEvent?>(null)` sinh chuỗi `"null"` và consumer từ chối [SH-ENVELOPE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | SH-ENVELOPE-0090 |
| 3 | **Tên kiểm thử** | Chốt chặn an toàn khi `SerializePayload<RecipePublishedEvent?>(null)` sinh chuỗi `"null"` và consumer từ chối [SH-ENVELOPE-0090] |
| 4 | **Mô tả kiểm thử** | Đảm bảo nếu một producer lỗi vô tình truyền tham chiếu `null` vào `SerializePayload`, consumer sẽ chặn bằng `JsonException` thay vì truyền `null` xuống DB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Gọi `var raw = IntegrationEventSerializer.SerializePayload<RecipePublishedEvent?>(null)`. 2) Truyền `raw` vào `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(raw)`. |
| 7 | **Dữ liệu để kiểm thử** | raw = SerializePayload<RecipePublishedEvent?>(null) -> "null" |
| 8 | **Kết quả mong đợi** | `raw` bằng `"null"` và `Deserialize` ném `JsonException("Could not deserialize RecipePublishedEvent integration event.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/IntegrationEventEnvelope.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |
