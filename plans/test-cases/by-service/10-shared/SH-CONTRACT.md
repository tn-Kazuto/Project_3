# SH-CONTRACT — Kiểm định Khóa JWT, Bộ Lọc 30% Xem Trước, Chia Doanh Thu 10/90 & Ràng buộc Shared DTOs

- **Service / Thư viện:** `10-shared` — `JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging` (.NET 10)
- **Phạm vi lớp & thành phần:** `JwtKeyValidator` (`MinimumKeyBytes = 32`), `ContentPreviewSanitizer` (`TruncateDelimitedListToHalf`, `TruncateTextToHalf`), `AppConstants` & `RevenueSplit` (`CalculateSplit`, `ResolveSplit`), `ApiResponse<T>`, `PagedResult<T>`, `UserClaimsDto`, và nhóm `BillingDtos`
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs`, `shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs`, `shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs`, `shared/JamesThew.Shared.Contracts/DTOs/Common/*.cs`, `shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs`
- **Fixture chuẩn:** Biên UTF-8 byte vs UTF-16 length trên `Jwt:Key` (40 dấu cách, tiếng Việt 3-byte, emoji 4-byte, NUL byte); regex dấu phẩy ngoài ngoặc đơn `,(?![^(]*\))` và chốt tỷ lệ câu `[0.15, 0.60]`; làm tròn `MidpointRounding.AwayFromZero` bảo toàn từng xu; chống chia 0 `PagedResult`; DataAnnotations & chống IDOR/rò rỉ PAN/CVV trên `BillingDtos`.
- **Tổng số test case:** **110** (`Critical`: 41 · `Major`: 55 · `Minor`: 14)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `SH-CONTRACT-0001` | Hằng số bảo mật `JwtKeyValidator.MinimumKeyBytes` bất biến bằng `32` (256-bit cho HMAC-SHA256) [SH-CONTRACT-0001] | Critical | Untested |
| 2 | `SH-CONTRACT-0002` | `JwtKeyValidator.GetRequiredKey(null)` ném `InvalidOperationException` chặn khởi động thiếu khóa [SH-CONTRACT-0002] | Critical | Untested |
| 3 | `SH-CONTRACT-0003` | `GetRequiredKey("")` từ chối khóa rỗng [SH-CONTRACT-0003] | Critical | Untested |
| 4 | `SH-CONTRACT-0004` | `GetRequiredKey(" ")` từ chối khóa chỉ có 1 khoảng trắng [SH-CONTRACT-0004] | Major | Untested |
| 5 | `SH-CONTRACT-0005` | Kiểm toán bảo mật: Khóa gồm 40 dấu cách (`40 UTF-8 bytes >= 32`) vẫn bị từ chối bởi `IsNullOrWhiteSpace` [SH-CONTRACT-0005] | Critical | Untested |
| 6 | `SH-CONTRACT-0006` | Từ chối chuỗi 40 ký tự tab/xuống dòng (`\t\r\n`) dù tổng số byte >= 32 [SH-CONTRACT-0006] | Major | Untested |
| 7 | `SH-CONTRACT-0007` | Từ chối khóa ASCII ngắn 1 byte (`"A"`) [SH-CONTRACT-0007] | Major | Untested |
| 8 | `SH-CONTRACT-0008` | Từ chối biên dưới sát ngưỡng: khóa ASCII đúng `31` byte (`31 < 32`) [SH-CONTRACT-0008] | Critical | Untested |
| 9 | `SH-CONTRACT-0009` | Chấp nhận biên tối thiểu hợp lệ: khóa ASCII đúng `32` byte (`32 == MinimumKeyBytes`) [SH-CONTRACT-0009] | Critical | Untested |
| 10 | `SH-CONTRACT-0010` | Chấp nhận biên ngay trên ngưỡng: khóa ASCII `33` byte [SH-CONTRACT-0010] | Major | Untested |
| 11 | `SH-CONTRACT-0011` | Chấp nhận khóa chuẩn 64 byte (512-bit) dùng cho môi trường QA/Staging [SH-CONTRACT-0011] | Major | Untested |
| 12 | `SH-CONTRACT-0012` | Chấp nhận khóa rất dài 512 byte (Base64 / PEM secret dài) không giới hạn trần nhân tạo [SH-CONTRACT-0012] | Minor | Untested |
| 13 | `SH-CONTRACT-0013` | Đếm theo byte UTF-8 (2 byte/ký tự): 15 ký tự `'é'` (`Length=15`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0013] | Major | Untested |
| 14 | `SH-CONTRACT-0014` | Đếm theo byte UTF-8 (2 byte/ký tự): 16 ký tự `'é'` (`Length=16`, `ByteCount=32 == 32`) được chấp nhận [SH-CONTRACT-0014] | Major | Untested |
| 15 | `SH-CONTRACT-0015` | Đếm theo byte UTF-8 tiếng Việt (3 byte/ký tự): 10 ký tự `'ở'` (`Length=10`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0015] | Major | Untested |
| 16 | `SH-CONTRACT-0016` | Kiểm toán Senior QA: 11 ký tự tiếng Việt `'ở'` (`Length=11`, `ByteCount=33 >= 32`) vượt qua kiểm tra byte dù entropy ký tự thấp [SH-CONTRACT-0016] | Major | Untested |
| 17 | `SH-CONTRACT-0017` | Biên cặp surrogate 4-byte UTF-8: 7 emoji `'🍜'` (`28 bytes`) bị từ chối, 8 emoji `'🍜'` (`32 bytes`) được chấp nhận [SH-CONTRACT-0017] | Minor | Untested |
| 18 | `SH-CONTRACT-0018` | Kiểm toán bảo toàn chuỗi không `Trim()`: khóa 30 ký tự bọc bởi 2 khoảng trắng hai đầu (`34 bytes`) trả về nguyên bản chưa cắt [SH-CONTRACT-0018] | Major | Untested |
| 19 | `SH-CONTRACT-0019` | Kiểm toán bảo mật: Chuỗi gồm 32 ký tự NUL (`'\0'` x 32) không bị `char.IsWhiteSpace` coi là khoảng trắng trong .NET [SH-CONTRACT-0019] | Major | Untested |
| 20 | `SH-CONTRACT-0020` | Từ chối khóa chỉ gồm 35 khoảng trắng Unicode không ngắt (`\u00A0` NBSP, 70 UTF-8 bytes) [SH-CONTRACT-0020] | Minor | Untested |
| 21 | `SH-CONTRACT-0021` | `TruncateDelimitedListToHalf(null)` trả về chuỗi rỗng `""` an toàn [SH-CONTRACT-0021] | Critical | Untested |
| 22 | `SH-CONTRACT-0022` | `TruncateDelimitedListToHalf` với chuỗi rỗng hoặc toàn khoảng trắng `"   \t "` trả về `""` [SH-CONTRACT-0022] | Major | Untested |
| 23 | `SH-CONTRACT-0023` | `TruncateDelimitedListToHalf` với chuỗi chỉ chứa dấu phân cách `"\r\n • \n • "` trả về `""` [SH-CONTRACT-0023] | Major | Untested |
| 24 | `SH-CONTRACT-0024` | Danh sách 2 dòng (`\n`): công thức 30% `Math.Max(1, Ceiling(2 * 0.3))` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0024] | Critical | Untested |
| 25 | `SH-CONTRACT-0025` | Danh sách 3 dòng (`\n`): `Ceiling(3 * 0.3) = Ceiling(0.9) = 1` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0025] | Major | Untested |
| 26 | `SH-CONTRACT-0026` | Danh sách 4 dòng (`\n`): `Ceiling(4 * 0.3) = Ceiling(1.2) = 2` giữ lại đúng `2` dòng đầu nối bằng `\n` [SH-CONTRACT-0026] | Critical | Untested |
| 27 | `SH-CONTRACT-0027` | Danh sách 10 nguyên liệu xuống dòng: `Ceiling(10 * 0.3) = 3` giữ đúng 30% (`3` dòng đầu) [SH-CONTRACT-0027] | Critical | Untested |
| 28 | `SH-CONTRACT-0028` | Chuẩn hóa dấu xuống dòng Windows CRLF (`\r\n`) và Mac cũ (`\r`) về chuẩn `\n` kèm `TrimEntries` [SH-CONTRACT-0028] | Major | Untested |
| 29 | `SH-CONTRACT-0029` | Tách danh sách theo ký tự bullet `•` (`"• Hành tím • Gừng nướng • Thảo quả • Quế thanh"`) [SH-CONTRACT-0029] | Major | Untested |
| 30 | `SH-CONTRACT-0030` | Danh sách pha trộn cả ký tự bullet `•` và xuống dòng `\r\n` trong cùng văn bản [SH-CONTRACT-0030] | Minor | Untested |
| 31 | `SH-CONTRACT-0031` | Một dòng chứa dấu phẩy khi `splitCommaWhenSingleLine = false` (mặc định): KHÔNG tách phẩy mà chuyển sang `TruncateTextToHalf` [SH-CONTRACT-0031] | Major | Untested |
| 32 | `SH-CONTRACT-0032` | Một dòng chứa 4 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ 2 mục nối bằng `", "` [SH-CONTRACT-0032] | Critical | Untested |
| 33 | `SH-CONTRACT-0033` | Một dòng chứa 10 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ đúng 3 mục đầu [SH-CONTRACT-0033] | Major | Untested |
| 34 | `SH-CONTRACT-0034` | Regex `OutsideParensCommaRegex` `,(?![^(]*\))`: KHÔNG cắt dấu phẩy nằm bên trong ngoặc đơn chú thích nguyên liệu! [SH-CONTRACT-0034] | Critical | Untested |
| 35 | `SH-CONTRACT-0035` | Nhiều cụm ngoặc đơn trên cùng một dòng nguyên liệu khi `splitCommaWhenSingleLine = true` [SH-CONTRACT-0035] | Major | Untested |
| 36 | `SH-CONTRACT-0036` | Kiểm toán an toàn Regex khi ngoặc đơn mở nhưng quên đóng (`"200g Thịt bò (thái lát, 10g Muối, 5g Tiêu, 15ml Dầu"`) [SH-CONTRACT-0036] | Major | Untested |
| 37 | `SH-CONTRACT-0037` | Ưu tiên tách dòng khi văn bản có `>= 2` dòng và mỗi dòng lại chứa dấu phẩy (`splitCommaWhenSingleLine = true`) [SH-CONTRACT-0037] | Major | Untested |
| 38 | `SH-CONTRACT-0038` | Một dòng có dấu phẩy thừa ở cuối nhưng chỉ có 1 mục thực (`"200g Bột mì,   "`) rơi xuống `TruncateTextToHalf` [SH-CONTRACT-0038] | Minor | Untested |
| 39 | `SH-CONTRACT-0039` | `TruncateTextToHalf(null)` và chuỗi khoảng trắng `"   \r\n "` trả về `""` [SH-CONTRACT-0039] | Major | Untested |
| 40 | `SH-CONTRACT-0040` | Đoạn văn gồm 4 câu cân đối kết thúc bằng `.`, `!`, `?`: giữ 2 câu đầu (`ratio` nằm trong `[0.15, 0.60]`) không thêm `...` [SH-CONTRACT-0040] | Critical | Untested |
| 41 | `SH-CONTRACT-0041` | Chốt chặn `ratio < 0.15`: câu 1 quá ngắn (`"Chú ý."`, 6 ký tự) so với câu 2 dài 200 ký tự -> tự chuyển sang cắt theo từ 30% + `...` [SH-CONTRACT-0041] | Critical | Untested |
| 42 | `SH-CONTRACT-0042` | Chốt chặn chống lộ nội dung trả phí `ratio > 0.60`: câu 1 dài 240 ký tự, câu 2 dài 20 ký tự -> chuyển sang cắt từ 30% + `...` [SH-CONTRACT-0042] | Critical | Untested |
| 43 | `SH-CONTRACT-0043` | Biên chính xác `ratio == 0.15` và `ratio == 0.60` (ranh giới bao gồm `is >= 0.15 and <= 0.6`) [SH-CONTRACT-0043] | Major | Untested |
| 44 | `SH-CONTRACT-0044` | Văn bản 1 câu dài 10 từ không có dấu chấm câu: cắt theo tích lũy ký tự `Ceiling(len * 0.3)` và gắn `"..."` [SH-CONTRACT-0044] | Major | Untested |
| 45 | `SH-CONTRACT-0045` | Văn bản chỉ có đúng 1 từ dài không khoảng trắng (`words.Length < 2`): trả về nguyên từ không gắn `...` [SH-CONTRACT-0045] | Minor | Untested |
| 46 | `SH-CONTRACT-0046` | Văn bản 2 từ trong đó từ đầu tiên đã dài hơn 70% tổng chuỗi: kẹp `splitWordCount = words.Length - 1 = 1` và gắn `...` [SH-CONTRACT-0046] | Major | Untested |
| 47 | `SH-CONTRACT-0047` | Văn bản 2 từ trong đó từ đầu ngắn chưa chạm 30% và vòng lặp lấy cả 2 từ: kẹp `splitWordCount >= words.Length` lùi về `1` từ! [SH-CONTRACT-0047] | Critical | Untested |
| 48 | `SH-CONTRACT-0048` | Chuẩn hóa nhiều khoảng trắng/tab/xuống dòng liên tiếp giữa các từ bằng `WhitespaceRegex` (`\s+`) khi fallback cắt từ [SH-CONTRACT-0048] | Minor | Untested |
| 49 | `SH-CONTRACT-0049` | Xử lý chữ viết tắt có dấu chấm (`"Dr. James đun 20 ph. Tắt bếp ngay!"`) trên `SentenceBoundaryRegex` `(?<=[.!?])\s+` [SH-CONTRACT-0049] | Minor | Untested |
| 50 | `SH-CONTRACT-0050` | Tính trung lập với chuỗi chứa ký tự HTML/script: không biến đổi hay thực thi mã, chỉ cắt văn bản thuần [SH-CONTRACT-0050] | Minor | Untested |
| 51 | `SH-CONTRACT-0051` | `RevenueSplit.CalculateSplit(10.00m)` cho gói `MONTHLY` ($10): chia chuẩn `Admin = 1.00m` (10%), `Chef = 9.00m` (90%) [SH-CONTRACT-0051] | Critical | Untested |
| 52 | `SH-CONTRACT-0052` | `RevenueSplit.CalculateSplit(100.00m)` cho gói `ANNUAL` ($100): chia chuẩn `Admin = 10.00m`, `Chef = 90.00m` [SH-CONTRACT-0052] | Critical | Untested |
| 53 | `SH-CONTRACT-0053` | `CalculateSplit(0.00m)` với doanh thu bằng 0 trả về `(0.00m, 0.00m)` [SH-CONTRACT-0053] | Major | Untested |
| 54 | `SH-CONTRACT-0054` | `CalculateSplit` kẹp doanh thu âm (`-50.00m` và `-0.01m`) về `(0.00m, 0.00m)` qua `Math.Max(0m, grossAmount)` [SH-CONTRACT-0054] | Critical | Untested |
| 55 | `SH-CONTRACT-0055` | Quy tắc làm tròn `MidpointRounding.AwayFromZero` tại điểm giữa nửa xu: `grossAmount = 0.05m` (`0.005m` -> `Admin = 0.01m`, `Chef = 0.04m`) [SH-CONTRACT-0055] | Critical | Untested |
| 56 | `SH-CONTRACT-0056` | Phân biệt rõ `AwayFromZero` với `ToEven` ở số lẻ `grossAmount = 0.25m` (`0.025m` -> `Admin = 0.03m`, `Chef = 0.22m`) [SH-CONTRACT-0056] | Major | Untested |
| 57 | `SH-CONTRACT-0057` | Làm tròn xuống dưới nửa xu: `grossAmount = 0.04m` (`0.004m` -> `Admin = 0.00m`, `Chef = 0.04m`) [SH-CONTRACT-0057] | Major | Untested |
| 58 | `SH-CONTRACT-0058` | Bảo toàn từng xu (Zero Penny Drift) trên số lẻ bất đối xứng `33.33m` và biên lớn `99999.99m` [SH-CONTRACT-0058] | Critical | Untested |
| 59 | `SH-CONTRACT-0059` | `ResolveSplit` giữ nguyên tỷ lệ đã lưu trong DB khi hợp lệ (`gross = 100m, storedAdmin = 15m, storedChef = 85m`) [SH-CONTRACT-0059] | Critical | Untested |
| 60 | `SH-CONTRACT-0060` | `ResolveSplit` tự tính lại bằng `CalculateSplit` khi `storedAdminShare = null` hoặc `storedChefShare = null` [SH-CONTRACT-0060] | Critical | Untested |
| 61 | `SH-CONTRACT-0061` | `ResolveSplit` từ chối dữ liệu lưu bị lệch tổng 1 xu (`1.00m + 8.99m != 10.00m`) và tự tính lại chuẩn [SH-CONTRACT-0061] | Critical | Untested |
| 62 | `SH-CONTRACT-0062` | `ResolveSplit` từ chối khoản chia âm gian lận dù tổng vẫn khớp (`storedAdmin = -5m, storedChef = 15m, gross = 10m`) [SH-CONTRACT-0062] | Critical | Untested |
| 63 | `SH-CONTRACT-0063` | `ResolveSplit` từ chối `grossAmount` âm ngay cả khi hai khoản lưu âm cộng lại khớp `grossAmount` [SH-CONTRACT-0063] | Major | Untested |
| 64 | `SH-CONTRACT-0064` | `ResolveSplit(0m, 0m, 0m)` chấp nhận bản ghi miễn phí 0 đồng hợp lệ [SH-CONTRACT-0064] | Minor | Untested |
| 65 | `SH-CONTRACT-0065` | Bất biến hằng số tỷ lệ `AdminCommissionRate = 0.10m`, `ChefShareRate = 0.90m`, `10% + 90% == 100%` [SH-CONTRACT-0065] | Major | Untested |
| 66 | `SH-CONTRACT-0066` | Kiểm toán phân quyền `AppConstants.Roles` và `AppConstants.RoleGroups`: `TipCreators` cố ý loại trừ `CHEF` theo SRS! [SH-CONTRACT-0066] | Critical | Untested |
| 67 | `SH-CONTRACT-0067` | Bất biến hằng số gói hội viên `AppConstants.Plans` (`MONTHLY`/`ANNUAL`/`YEARLY`, `$10`/`$100`, `30`/`365` ngày) [SH-CONTRACT-0067] | Major | Untested |
| 68 | `SH-CONTRACT-0068` | Bất biến hằng số `AppConstants.ContentTypes` (`Article`, `Video`, `Talkshow`, `Liveshow`) và `ContestTypes` (`RECIPE`, `TIP`) [SH-CONTRACT-0068] | Major | Untested |
| 69 | `SH-CONTRACT-0069` | Bất biến 4 tên header định danh nội bộ `AppConstants.GatewayHeaders` đồng bộ giữa Gateway và Microservices [SH-CONTRACT-0069] | Critical | Untested |
| 70 | `SH-CONTRACT-0070` | Bất biến bộ hằng số hàng đợi VIP Pub/Sub `AppConstants.RabbitMq` [SH-CONTRACT-0070] | Major | Untested |
| 71 | `SH-CONTRACT-0071` | `ApiResponse<T>.Ok(data)` gán mặc định `Success = true`, `Message = "Success"`, `Timestamp` chuẩn UTC [SH-CONTRACT-0071] | Critical | Untested |
| 72 | `SH-CONTRACT-0072` | `ApiResponse<T>.Ok(data, customMessage)` bảo toàn thông điệp thành công tùy chỉnh [SH-CONTRACT-0072] | Major | Untested |
| 73 | `SH-CONTRACT-0073` | `ApiResponse<object?>.Ok(null)` cho phép phản hồi thành công không kèm payload dữ liệu (200 OK sau lệnh xóa/cập nhật) [SH-CONTRACT-0073] | Major | Untested |
| 74 | `SH-CONTRACT-0074` | `ApiResponse<T>.Fail(message)` trên kiểu tham chiếu gán `Success = false` và `Data = null` [SH-CONTRACT-0074] | Critical | Untested |
| 75 | `SH-CONTRACT-0075` | `ApiResponse<int>.Fail(message)` trên kiểu giá trị (value type) gán `Success = false` và `Data = 0` (`default(int)`) [SH-CONTRACT-0075] | Major | Untested |
| 76 | `SH-CONTRACT-0076` | Round-trip JSON `ApiResponse<PagedResult<string>>` qua `JsonSerializerDefaults.Web` (camelCase cho React frontend) [SH-CONTRACT-0076] | Major | Untested |
| 77 | `SH-CONTRACT-0077` | Trạng thái khởi tạo mặc định `new PagedResult<T>()`: `Items` khác null (`[]`) và `TotalPages == 0` không chia cho 0 [SH-CONTRACT-0077] | Critical | Untested |
| 78 | `SH-CONTRACT-0078` | `PagedResult<T>.TotalPages` khi phép chia chẵn (`TotalCount = 50, PageSize = 10` -> `TotalPages = 5`) [SH-CONTRACT-0078] | Major | Untested |
| 79 | `SH-CONTRACT-0079` | `PagedResult<T>.TotalPages` làm tròn lên `Math.Ceiling` khi có số dư (`TotalCount = 51, PageSize = 10` -> `6`; `1 / 50` -> `1`) [SH-CONTRACT-0079] | Major | Untested |
| 80 | `SH-CONTRACT-0080` | Chốt chặn chống `DivideByZeroException` khi `PageSize = 0` hoặc `PageSize = -10` dù `TotalCount = 100` [SH-CONTRACT-0080] | Critical | Untested |
| 81 | `SH-CONTRACT-0081` | Danh sách rỗng với `PageSize` dương (`TotalCount = 0, PageIndex = 1, PageSize = 20`): `TotalPages = 0`, không có trang trước/sau [SH-CONTRACT-0081] | Major | Untested |
| 82 | `SH-CONTRACT-0082` | Điều hướng tại trang đầu tiên (`PageIndex = 1, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0082] | Major | Untested |
| 83 | `SH-CONTRACT-0083` | Điều hướng tại trang giữa (`PageIndex = 2, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0083] | Major | Untested |
| 84 | `SH-CONTRACT-0084` | Điều hướng tại trang cuối cùng (`PageIndex = 3, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0084] | Major | Untested |
| 85 | `SH-CONTRACT-0085` | Kết quả gói gọn trong duy nhất 1 trang (`PageIndex = 1, TotalCount = 8, PageSize = 10` -> `TotalPages = 1`) [SH-CONTRACT-0085] | Minor | Untested |
| 86 | `SH-CONTRACT-0086` | Kiểm toán biên `PageIndex` vượt quá `TotalPages` (`PageIndex = 5, TotalPages = 2`): `HasPreviousPage = true`, `HasNextPage = false` [SH-CONTRACT-0086] | Minor | Untested |
| 87 | `SH-CONTRACT-0087` | Mặc định an toàn tối thiểu đặc quyền (Fail-Closed Guest) của `new UserClaimsDto()` [SH-CONTRACT-0087] | Critical | Untested |
| 88 | `SH-CONTRACT-0088` | Ánh xạ đầy đủ và round-trip JSON của `UserClaimsDto` cho hội viên VIP đang hoạt động [SH-CONTRACT-0088] | Major | Untested |
| 89 | `SH-CONTRACT-0089` | `BillingCheckoutRequest` hợp lệ đầy đủ các trường vượt qua `Validator.TryValidateObject(..., validateAllProperties: true)` [SH-CONTRACT-0089] | Critical | Untested |
| 90 | `SH-CONTRACT-0090` | `BillingCheckoutRequest.UserId` bằng `0` (mặc định khi khuyết JSON) hoặc âm `-1` bị chặn bởi `[Range(1, int.MaxValue)]` [SH-CONTRACT-0090] | Critical | Untested |
| 91 | `SH-CONTRACT-0091` | `BillingCheckoutRequest.UserId` ở biên cực đại `int.MaxValue` (`2147483647`) được chấp nhận [SH-CONTRACT-0091] | Minor | Untested |
| 92 | `SH-CONTRACT-0092` | `BillingCheckoutRequest.Email` rỗng hoặc sai định dạng (`"invalid-email"`) bị chặn bởi `[Required, EmailAddress]` [SH-CONTRACT-0092] | Critical | Untested |
| 93 | `SH-CONTRACT-0093` | Biên độ dài `BillingCheckoutRequest.Email`: `150` ký tự được nhận, `151` ký tự bị chặn bởi `[StringLength(150)]` [SH-CONTRACT-0093] | Major | Untested |
| 94 | `SH-CONTRACT-0094` | Biên độ dài `BillingCheckoutRequest.FullName`: rỗng bị chặn, `100` ký tự hợp lệ, `101` ký tự bị chặn [SH-CONTRACT-0094] | Major | Untested |
| 95 | `SH-CONTRACT-0095` | Biên độ dài `PlanType` trên cả 3 request DTO: rỗng bị chặn, `10` ký tự hợp lệ (`"MONTHLY"`/`"ANNUAL"`), `11` ký tự bị chặn [SH-CONTRACT-0095] | Major | Untested |
| 96 | `SH-CONTRACT-0096` | Biên độ dài `CardHolderName` (`max 100`), `CardNumber` (`max 32`) và `ExpiryDate` (`max 10`) trên `BillingCheckoutRequest` [SH-CONTRACT-0096] | Major | Untested |
| 97 | `SH-CONTRACT-0097` | Biên dưới `Cvv`: rỗng `""` và 2 ký tự `"12"` bị từ chối bởi `[Required, StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0097] | Critical | Untested |
| 98 | `SH-CONTRACT-0098` | Biên hợp lệ `Cvv`: 3 ký tự (`"123"` Visa/Mastercard) và 4 ký tự (`"1234"` Amex) đều được chấp nhận [SH-CONTRACT-0098] | Critical | Untested |
| 99 | `SH-CONTRACT-0099` | Biên trên `Cvv`: 5 ký tự (`"12345"`) bị từ chối bởi `[StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0099] | Major | Untested |
| 100 | `SH-CONTRACT-0100` | Kiểm toán Senior QA: `Cvv = "abcd"` và `CardNumber = "not-digits"` vượt qua lớp DTO `[StringLength]` do chưa gắn `[RegularExpression]` [SH-CONTRACT-0100] | Major | Untested |
| 101 | `SH-CONTRACT-0101` | Thiết kế chống giả mạo định danh (Anti-IDOR) trên `CreateSubscriptionCheckoutRequest`: cố ý KHÔNG có thuộc tính `UserId` và `Email` [SH-CONTRACT-0101] | Critical | Untested |
| 102 | `SH-CONTRACT-0102` | Xác thực đầy đủ 5 trường bắt buộc của `CreateSubscriptionCheckoutRequest` với `Validator.TryValidateObject` [SH-CONTRACT-0102] | Major | Untested |
| 103 | `SH-CONTRACT-0103` | `PaymentChargeRequest.Amount` bằng `0m` (mặc định khi bỏ sót) hoặc âm `-10.00m` bị chặn bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0103] | Critical | Untested |
| 104 | `SH-CONTRACT-0104` | `PaymentChargeRequest.Amount` dưới ngưỡng 1 xu (`0.009m`) bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0104] | Major | Untested |
| 105 | `SH-CONTRACT-0105` | Biên hợp lệ tối thiểu và tối đa của `PaymentChargeRequest.Amount`: `0.01m` và `100000m` được chấp nhận [SH-CONTRACT-0105] | Critical | Untested |
| 106 | `SH-CONTRACT-0106` | Biên vượt trần `PaymentChargeRequest.Amount = 100000.01m` bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0106] | Major | Untested |
| 107 | `SH-CONTRACT-0107` | `PaymentChargeRequest.SubscriptionId` (`Guid?`) chấp nhận cả `null` (đăng ký mới) lẫn `Guid` hợp lệ (gia hạn) [SH-CONTRACT-0107] | Major | Untested |
| 108 | `SH-CONTRACT-0108` | Hợp đồng bảo mật PCI-DSS trên `PaymentChargeResultDto` và `BillingPaymentDto`: chỉ chứa `CardLast4`, tuyệt đối KHÔNG có `CardNumber` hay `Cvv` [SH-CONTRACT-0108] | Critical | Untested |
| 109 | `SH-CONTRACT-0109` | Tương thích ngược tham số mặc định `AdminShareAmount = null, ChefShareAmount = null` và `LegacySourcePaymentId` trên `InternalBillingPaymentDto` [SH-CONTRACT-0109] | Major | Untested |
| 110 | `SH-CONTRACT-0110` | Bất biến `init`-only và record value equality trên `BillingSubscriptionDto` [SH-CONTRACT-0110] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. SH-CONTRACT-0001 — Hằng số bảo mật `JwtKeyValidator.MinimumKeyBytes` bất biến bằng `32` (256-bit cho HMAC-SHA256) [SH-CONTRACT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0001 |
| 3 | **Tên kiểm thử** | Hằng số bảo mật `JwtKeyValidator.MinimumKeyBytes` bất biến bằng `32` (256-bit cho HMAC-SHA256) [SH-CONTRACT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hằng số `public const int MinimumKeyBytes = 32` đảm bảo đủ độ dài khóa tối thiểu của thuật toán `HS256`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: JwtKeyValidator.MinimumKeyBytes. 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | JwtKeyValidator.MinimumKeyBytes |
| 8 | **Kết quả mong đợi** | Giá trị hằng số bằng đúng `32`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. SH-CONTRACT-0002 — `JwtKeyValidator.GetRequiredKey(null)` ném `InvalidOperationException` chặn khởi động thiếu khóa [SH-CONTRACT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0002 |
| 3 | **Tên kiểm thử** | `JwtKeyValidator.GetRequiredKey(null)` ném `InvalidOperationException` chặn khởi động thiếu khóa [SH-CONTRACT-0002] |
| 4 | **Mô tả kiểm thử** | Đảm bảo mọi microservice và Gateway đều fail-fast ngay khi thiếu cấu hình `Jwt:Key`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = null. 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = null |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` với thông điệp chính xác `"Jwt:Key must be configured with at least 32 bytes."`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. SH-CONTRACT-0003 — `GetRequiredKey("")` từ chối khóa rỗng [SH-CONTRACT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0003 |
| 3 | **Tên kiểm thử** | `GetRequiredKey("")` từ chối khóa rỗng [SH-CONTRACT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuỗi rỗng `string.Empty` truyền vào `GetRequiredKey`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = "". 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = "" |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException("Jwt:Key must be configured with at least 32 bytes.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. SH-CONTRACT-0004 — `GetRequiredKey(" ")` từ chối khóa chỉ có 1 khoảng trắng [SH-CONTRACT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0004 |
| 3 | **Tên kiểm thử** | `GetRequiredKey(" ")` từ chối khóa chỉ có 1 khoảng trắng [SH-CONTRACT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra điều kiện `string.IsNullOrWhiteSpace(key)` với chuỗi ngắn toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = " ". 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = " " |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. SH-CONTRACT-0005 — Kiểm toán bảo mật: Khóa gồm 40 dấu cách (`40 UTF-8 bytes >= 32`) vẫn bị từ chối bởi `IsNullOrWhiteSpace` [SH-CONTRACT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0005 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo mật: Khóa gồm 40 dấu cách (`40 UTF-8 bytes >= 32`) vẫn bị từ chối bởi `IsNullOrWhiteSpace` [SH-CONTRACT-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh điều kiện `string.IsNullOrWhiteSpace(key)` đứng trước phép đếm byte để chặn khóa rỗng núp bóng đủ 32 byte khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = new string(' ', 40) (ByteCount = 40). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = new string(' ', 40) (ByteCount = 40) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` bất chấp `GetByteCount(key) == 40 >= 32`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. SH-CONTRACT-0006 — Từ chối chuỗi 40 ký tự tab/xuống dòng (`\t\r\n`) dù tổng số byte >= 32 [SH-CONTRACT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0006 |
| 3 | **Tên kiểm thử** | Từ chối chuỗi 40 ký tự tab/xuống dòng (`\t\r\n`) dù tổng số byte >= 32 [SH-CONTRACT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra các ký tự điều khiển trắng khác với độ dài >= 32 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('\t\r\n ', 10) (40 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('\t\r\n ', 10) (40 bytes) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. SH-CONTRACT-0007 — Từ chối khóa ASCII ngắn 1 byte (`"A"`) [SH-CONTRACT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0007 |
| 3 | **Tên kiểm thử** | Từ chối khóa ASCII ngắn 1 byte (`"A"`) [SH-CONTRACT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khóa quá ngắn dưới ngưỡng tối thiểu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = "A" (1 byte). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = "A" (1 byte) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. SH-CONTRACT-0008 — Từ chối biên dưới sát ngưỡng: khóa ASCII đúng `31` byte (`31 < 32`) [SH-CONTRACT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0008 |
| 3 | **Tên kiểm thử** | Từ chối biên dưới sát ngưỡng: khóa ASCII đúng `31` byte (`31 < 32`) [SH-CONTRACT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử phân tích giá trị biên (BVA) ngay sát dưới `MinimumKeyBytes`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = new string('K', 31) (31 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = new string('K', 31) (31 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException("Jwt:Key must be configured with at least 32 bytes.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. SH-CONTRACT-0009 — Chấp nhận biên tối thiểu hợp lệ: khóa ASCII đúng `32` byte (`32 == MinimumKeyBytes`) [SH-CONTRACT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0009 |
| 3 | **Tên kiểm thử** | Chấp nhận biên tối thiểu hợp lệ: khóa ASCII đúng `32` byte (`32 == MinimumKeyBytes`) [SH-CONTRACT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử giá trị biên hợp lệ nhỏ nhất cho `HS256`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = "0123456789abcdef0123456789abcdef" (32 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = "0123456789abcdef0123456789abcdef" (32 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Không ném lỗi; trả về nguyên vẹn chuỗi khóa 32 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. SH-CONTRACT-0010 — Chấp nhận biên ngay trên ngưỡng: khóa ASCII `33` byte [SH-CONTRACT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0010 |
| 3 | **Tên kiểm thử** | Chấp nhận biên ngay trên ngưỡng: khóa ASCII `33` byte [SH-CONTRACT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử BVA tại `MinimumKeyBytes + 1`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = new string('S', 33) (33 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = new string('S', 33) (33 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Trả về nguyên vẹn chuỗi khóa 33 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. SH-CONTRACT-0011 — Chấp nhận khóa chuẩn 64 byte (512-bit) dùng cho môi trường QA/Staging [SH-CONTRACT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0011 |
| 3 | **Tên kiểm thử** | Chấp nhận khóa chuẩn 64 byte (512-bit) dùng cho môi trường QA/Staging [SH-CONTRACT-0011] |
| 4 | **Mô tả kiểm thử** | Xác minh khóa độ dài tiêu chuẩn 64 ký tự ngẫu nhiên hoạt động ổn định. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = 64-char random alphanumeric QA secret. 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = 64-char random alphanumeric QA secret |
| 8 | **Kết quả mong đợi** | Trả về đúng chuỗi 64 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. SH-CONTRACT-0012 — Chấp nhận khóa rất dài 512 byte (Base64 / PEM secret dài) không giới hạn trần nhân tạo [SH-CONTRACT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0012 |
| 3 | **Tên kiểm thử** | Chấp nhận khóa rất dài 512 byte (Base64 / PEM secret dài) không giới hạn trần nhân tạo [SH-CONTRACT-0012] |
| 4 | **Mô tả kiểm thử** | Đảm bảo bộ kiểm tra không cắt bớt hay chặn khóa bảo mật dài. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = 512-char Base64 string. 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = 512-char Base64 string |
| 8 | **Kết quả mong đợi** | Trả về nguyên vẹn chuỗi 512 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. SH-CONTRACT-0013 — Đếm theo byte UTF-8 (2 byte/ký tự): 15 ký tự `'é'` (`Length=15`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0013 |
| 3 | **Tên kiểm thử** | Đếm theo byte UTF-8 (2 byte/ký tự): 15 ký tự `'é'` (`Length=15`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0013] |
| 4 | **Mô tả kiểm thử** | Chứng minh `Encoding.UTF8.GetByteCount(key)` được dùng thay vì `key.Length`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('é', 15) (15 UTF-16 chars, 30 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('é', 15) (15 UTF-16 chars, 30 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` vì 30 byte < 32 byte. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. SH-CONTRACT-0014 — Đếm theo byte UTF-8 (2 byte/ký tự): 16 ký tự `'é'` (`Length=16`, `ByteCount=32 == 32`) được chấp nhận [SH-CONTRACT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0014 |
| 3 | **Tên kiểm thử** | Đếm theo byte UTF-8 (2 byte/ký tự): 16 ký tự `'é'` (`Length=16`, `ByteCount=32 == 32`) được chấp nhận [SH-CONTRACT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng biên đúng 32 byte UTF-8 dù độ dài chuỗi C# `key.Length` chỉ là 16. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('é', 16) (16 UTF-16 chars, 32 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('é', 16) (16 UTF-16 chars, 32 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Trả về chuỗi 16 ký tự `'é'` do đạt đúng 32 byte UTF-8. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. SH-CONTRACT-0015 — Đếm theo byte UTF-8 tiếng Việt (3 byte/ký tự): 10 ký tự `'ở'` (`Length=10`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0015 |
| 3 | **Tên kiểm thử** | Đếm theo byte UTF-8 tiếng Việt (3 byte/ký tự): 10 ký tự `'ở'` (`Length=10`, `ByteCount=30 < 32`) bị từ chối [SH-CONTRACT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên dưới với ký tự tiếng Việt có dấu thuộc vùng 3-byte UTF-8 (`U+1EDF`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('ở', 10) (30 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('ở', 10) (30 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. SH-CONTRACT-0016 — Kiểm toán Senior QA: 11 ký tự tiếng Việt `'ở'` (`Length=11`, `ByteCount=33 >= 32`) vượt qua kiểm tra byte dù entropy ký tự thấp [SH-CONTRACT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0016 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: 11 ký tự tiếng Việt `'ở'` (`Length=11`, `ByteCount=33 >= 32`) vượt qua kiểm tra byte dù entropy ký tự thấp [SH-CONTRACT-0016] |
| 4 | **Mô tả kiểm thử** | Ghi nhận sự khác biệt giữa độ dài byte UTF-8 kỹ thuật cho `SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))` và độ mạnh mật mã học thực tế. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('ở', 11) (11 chars, 33 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('ở', 11) (11 chars, 33 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Hàm chấp nhận và trả về chuỗi 11 ký tự vì `SymmetricSecurityKey` nhận mảng 33 byte >= 256 bit; ghi chú vận hành khuyên dùng khóa ASCII/Base64 ngẫu nhiên >= 32 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Phân tích bảo mật dòng 11 `JwtKeyValidator.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. SH-CONTRACT-0017 — Biên cặp surrogate 4-byte UTF-8: 7 emoji `'🍜'` (`28 bytes`) bị từ chối, 8 emoji `'🍜'` (`32 bytes`) được chấp nhận [SH-CONTRACT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0017 |
| 3 | **Tên kiểm thử** | Biên cặp surrogate 4-byte UTF-8: 7 emoji `'🍜'` (`28 bytes`) bị từ chối, 8 emoji `'🍜'` (`32 bytes`) được chấp nhận [SH-CONTRACT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng phép đếm UTF-8 chính xác trên surrogate pairs (`key.Length` = 14 vs 16 UTF-16 code units). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: Sample A: repeat('🍜', 7) (28B) \| Sample B: repeat('🍜', 8) (32B). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | Sample A: repeat('🍜', 7) (28B) \| Sample B: repeat('🍜', 8) (32B) |
| 8 | **Kết quả mong đợi** | Sample A ném `InvalidOperationException`; Sample B trả về nguyên chuỗi 8 emoji. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. SH-CONTRACT-0018 — Kiểm toán bảo toàn chuỗi không `Trim()`: khóa 30 ký tự bọc bởi 2 khoảng trắng hai đầu (`34 bytes`) trả về nguyên bản chưa cắt [SH-CONTRACT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0018 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo toàn chuỗi không `Trim()`: khóa 30 ký tự bọc bởi 2 khoảng trắng hai đầu (`34 bytes`) trả về nguyên bản chưa cắt [SH-CONTRACT-0018] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `GetRequiredKey` không âm thầm `.Trim()` làm lệch chữ ký JWT giữa service dùng `JwtKeyValidator` và service đọc trực tiếp `IConfiguration["Jwt:Key"]`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = "  " + repeat("X", 30) + "  " (34 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = "  " + repeat("X", 30) + "  " (34 bytes) |
| 8 | **Kết quả mong đợi** | Trả về nguyên chuỗi 34 ký tự giữ cả khoảng trắng hai đầu (`return key;` dòng 16). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. SH-CONTRACT-0019 — Kiểm toán bảo mật: Chuỗi gồm 32 ký tự NUL (`'\0'` x 32) không bị `char.IsWhiteSpace` coi là khoảng trắng trong .NET [SH-CONTRACT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0019 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo mật: Chuỗi gồm 32 ký tự NUL (`'\0'` x 32) không bị `char.IsWhiteSpace` coi là khoảng trắng trong .NET [SH-CONTRACT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi đặc thù của `.NET string.IsNullOrWhiteSpace` với ký tự `\0` (zero-entropy key `0x00 * 32`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = new string('\0', 32). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = new string('\0', 32) |
| 8 | **Kết quả mong đợi** | Trong .NET, `IsNullOrWhiteSpace` trả `false` cho `'\0'` và `GetByteCount == 32` nên hàm trả về chuỗi; ghi nhận khuyến nghị kiểm tra chống NUL byte / low-entropy key nếu đọc từ file nhị phân lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Phát hiện kiểm toán edge-case bảo mật .NET runtime. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. SH-CONTRACT-0020 — Từ chối khóa chỉ gồm 35 khoảng trắng Unicode không ngắt (`\u00A0` NBSP, 70 UTF-8 bytes) [SH-CONTRACT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0020 |
| 3 | **Tên kiểm thử** | Từ chối khóa chỉ gồm 35 khoảng trắng Unicode không ngắt (`\u00A0` NBSP, 70 UTF-8 bytes) [SH-CONTRACT-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh `string.IsNullOrWhiteSpace` nhận diện đầy đủ khoảng trắng Unicode đa byte. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị giá trị khóa kiểm thử: key = repeat('\u00A0', 35) (70 UTF-8 bytes). 2) Gọi `JwtKeyValidator.GetRequiredKey(key)`. 3) Kiểm tra giá trị trả về hoặc ngoại lệ `InvalidOperationException` kèm thông điệp chính xác. |
| 7 | **Dữ liệu để kiểm thử** | key = repeat('\u00A0', 35) (70 UTF-8 bytes) |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` vì toàn bộ chuỗi là Unicode whitespace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Security/JwtKeyValidator.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. SH-CONTRACT-0021 — `TruncateDelimitedListToHalf(null)` trả về chuỗi rỗng `""` an toàn [SH-CONTRACT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0021 |
| 3 | **Tên kiểm thử** | `TruncateDelimitedListToHalf(null)` trả về chuỗi rỗng `""` an toàn [SH-CONTRACT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = null. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = null |
| 8 | **Kết quả mong đợi** | Trả về `string.Empty`, không ném `NullReferenceException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. SH-CONTRACT-0022 — `TruncateDelimitedListToHalf` với chuỗi rỗng hoặc toàn khoảng trắng `"   \t "` trả về `""` [SH-CONTRACT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0022 |
| 3 | **Tên kiểm thử** | `TruncateDelimitedListToHalf` với chuỗi rỗng hoặc toàn khoảng trắng `"   \t "` trả về `""` [SH-CONTRACT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "   \t  ". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "   \t  " |
| 8 | **Kết quả mong đợi** | Trả về `string.Empty`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. SH-CONTRACT-0023 — `TruncateDelimitedListToHalf` với chuỗi chỉ chứa dấu phân cách `"\r\n • \n • "` trả về `""` [SH-CONTRACT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0023 |
| 3 | **Tên kiểm thử** | `TruncateDelimitedListToHalf` với chuỗi chỉ chứa dấu phân cách `"\r\n • \n • "` trả về `""` [SH-CONTRACT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "\r\n • \n • ". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "\r\n • \n • " |
| 8 | **Kết quả mong đợi** | Sau khi tách với `RemoveEmptyEntries \| TrimEntries`, mảng `lines` rỗng -> trả về `string.Empty`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. SH-CONTRACT-0024 — Danh sách 2 dòng (`\n`): công thức 30% `Math.Max(1, Ceiling(2 * 0.3))` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0024 |
| 3 | **Tên kiểm thử** | Danh sách 2 dòng (`\n`): công thức 30% `Math.Max(1, Ceiling(2 * 0.3))` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Bước 1: Sơ chế xương\nBước 2: Hầm 8 tiếng bí mật". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Bước 1: Sơ chế xương\nBước 2: Hầm 8 tiếng bí mật" |
| 8 | **Kết quả mong đợi** | Trả về `"Bước 1: Sơ chế xương"` (ẩn hoàn toàn dòng 2 của công thức trả phí). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. SH-CONTRACT-0025 — Danh sách 3 dòng (`\n`): `Ceiling(3 * 0.3) = Ceiling(0.9) = 1` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0025 |
| 3 | **Tên kiểm thử** | Danh sách 3 dòng (`\n`): `Ceiling(3 * 0.3) = Ceiling(0.9) = 1` giữ lại đúng `1` dòng đầu [SH-CONTRACT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Dòng 1\nDòng 2\nDòng 3". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Dòng 1\nDòng 2\nDòng 3" |
| 8 | **Kết quả mong đợi** | Trả về `"Dòng 1"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. SH-CONTRACT-0026 — Danh sách 4 dòng (`\n`): `Ceiling(4 * 0.3) = Ceiling(1.2) = 2` giữ lại đúng `2` dòng đầu nối bằng `\n` [SH-CONTRACT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0026 |
| 3 | **Tên kiểm thử** | Danh sách 4 dòng (`\n`): `Ceiling(4 * 0.3) = Ceiling(1.2) = 2` giữ lại đúng `2` dòng đầu nối bằng `\n` [SH-CONTRACT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Dòng 1\nDòng 2\nDòng 3\nDòng 4". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Dòng 1\nDòng 2\nDòng 3\nDòng 4" |
| 8 | **Kết quả mong đợi** | Trả về `"Dòng 1\nDòng 2"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. SH-CONTRACT-0027 — Danh sách 10 nguyên liệu xuống dòng: `Ceiling(10 * 0.3) = 3` giữ đúng 30% (`3` dòng đầu) [SH-CONTRACT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0027 |
| 3 | **Tên kiểm thử** | Danh sách 10 nguyên liệu xuống dòng: `Ceiling(10 * 0.3) = 3` giữ đúng 30% (`3` dòng đầu) [SH-CONTRACT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: 10 dòng nguyên liệu `Item 1` .. `Item 10`. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | 10 dòng nguyên liệu `Item 1` .. `Item 10` |
| 8 | **Kết quả mong đợi** | Trả về đúng 3 dòng `"Item 1\nItem 2\nItem 3"` (mặc dù tên hàm giữ hậu tố lịch sử `...ToHalf`, logic thực thi đúng 30% theo SRS). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. SH-CONTRACT-0028 — Chuẩn hóa dấu xuống dòng Windows CRLF (`\r\n`) và Mac cũ (`\r`) về chuẩn `\n` kèm `TrimEntries` [SH-CONTRACT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0028 |
| 3 | **Tên kiểm thử** | Chuẩn hóa dấu xuống dòng Windows CRLF (`\r\n`) và Mac cũ (`\r`) về chuẩn `\n` kèm `TrimEntries` [SH-CONTRACT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "  100g Bơ  \r\n\r\n  200g Bột  \r  5g Muối  \r  2 Quả trứng  ". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "  100g Bơ  \r\n\r\n  200g Bột  \r  5g Muối  \r  2 Quả trứng  " |
| 8 | **Kết quả mong đợi** | Bỏ dòng trống, cắt khoảng trắng thừa và trả về `"100g Bơ\n200g Bột"` (2/4 mục). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. SH-CONTRACT-0029 — Tách danh sách theo ký tự bullet `•` (`"• Hành tím • Gừng nướng • Thảo quả • Quế thanh"`) [SH-CONTRACT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0029 |
| 3 | **Tên kiểm thử** | Tách danh sách theo ký tự bullet `•` (`"• Hành tím • Gừng nướng • Thảo quả • Quế thanh"`) [SH-CONTRACT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "• Hành tím • Gừng nướng • Thảo quả • Quế thanh". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "• Hành tím • Gừng nướng • Thảo quả • Quế thanh" |
| 8 | **Kết quả mong đợi** | Tách được 4 mục, lấy `Ceiling(4 * 0.3) = 2` mục trả về `"Hành tím\nGừng nướng"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. SH-CONTRACT-0030 — Danh sách pha trộn cả ký tự bullet `•` và xuống dòng `\r\n` trong cùng văn bản [SH-CONTRACT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0030 |
| 3 | **Tên kiểm thử** | Danh sách pha trộn cả ký tự bullet `•` và xuống dòng `\r\n` trong cùng văn bản [SH-CONTRACT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "• Mục 1\r\n• Mục 2 • Mục 3\n• Mục 4". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "• Mục 1\r\n• Mục 2 • Mục 3\n• Mục 4" |
| 8 | **Kết quả mong đợi** | Tách sạch thành 4 mục không dính lại dấu `•`, trả về `"Mục 1\nMục 2"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. SH-CONTRACT-0031 — Một dòng chứa dấu phẩy khi `splitCommaWhenSingleLine = false` (mặc định): KHÔNG tách phẩy mà chuyển sang `TruncateTextToHalf` [SH-CONTRACT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0031 |
| 3 | **Tên kiểm thử** | Một dòng chứa dấu phẩy khi `splitCommaWhenSingleLine = false` (mặc định): KHÔNG tách phẩy mà chuyển sang `TruncateTextToHalf` [SH-CONTRACT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Muối biển, Tiêu đen, Dầu ô liu, Tỏi băm"; splitCommaWhenSingleLine = false. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Muối biển, Tiêu đen, Dầu ô liu, Tỏi băm"; splitCommaWhenSingleLine = false |
| 8 | **Kết quả mong đợi** | Không tách theo dấu phẩy; ủy quyền xuống `TruncateTextToHalf` cắt theo từ kèm hậu tố `"..."`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. SH-CONTRACT-0032 — Một dòng chứa 4 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ 2 mục nối bằng `", "` [SH-CONTRACT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0032 |
| 3 | **Tên kiểm thử** | Một dòng chứa 4 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ 2 mục nối bằng `", "` [SH-CONTRACT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Muối biển, Tiêu đen, Dầu ô liu, Tỏi băm"; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Muối biển, Tiêu đen, Dầu ô liu, Tỏi băm"; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | Trả về `"Muối biển, Tiêu đen"` (`Ceiling(4 * 0.3) = 2`), không có dấu `...`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. SH-CONTRACT-0033 — Một dòng chứa 10 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ đúng 3 mục đầu [SH-CONTRACT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0033 |
| 3 | **Tên kiểm thử** | Một dòng chứa 10 nguyên liệu ngăn cách dấu phẩy khi `splitCommaWhenSingleLine = true`: giữ đúng 3 mục đầu [SH-CONTRACT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: 10 nguyên liệu `Ing1, Ing2, ..., Ing10`; `splitCommaWhenSingleLine = true`. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | 10 nguyên liệu `Ing1, Ing2, ..., Ing10`; `splitCommaWhenSingleLine = true` |
| 8 | **Kết quả mong đợi** | Trả về `"Ing1, Ing2, Ing3"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. SH-CONTRACT-0034 — Regex `OutsideParensCommaRegex` `,(?![^(]*\))`: KHÔNG cắt dấu phẩy nằm bên trong ngoặc đơn chú thích nguyên liệu! [SH-CONTRACT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0034 |
| 3 | **Tên kiểm thử** | Regex `OutsideParensCommaRegex` `,(?![^(]*\))`: KHÔNG cắt dấu phẩy nằm bên trong ngoặc đơn chú thích nguyên liệu! [SH-CONTRACT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "200g Bơ lạt (để mềm, cắt vuông, không muối), 300g Bột mì, 10g Muối, 2 Trứng gà"; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "200g Bơ lạt (để mềm, cắt vuông, không muối), 300g Bột mì, 10g Muối, 2 Trứng gà"; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | Các dấu phẩy trong `(để mềm, cắt vuông, không muối)` được bảo toàn nguyên khối; tổng 4 mục -> trả về `"200g Bơ lạt (để mềm, cắt vuông, không muối), 300g Bột mì"`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. SH-CONTRACT-0035 — Nhiều cụm ngoặc đơn trên cùng một dòng nguyên liệu khi `splitCommaWhenSingleLine = true` [SH-CONTRACT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0035 |
| 3 | **Tên kiểm thử** | Nhiều cụm ngoặc đơn trên cùng một dòng nguyên liệu khi `splitCommaWhenSingleLine = true` [SH-CONTRACT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Bò Wagyu (A5, thái mỏng), Nước tương (Nhật, ủ 2 năm), Rượu Mirin (ngọt, nguyên chất), Gừng tươi"; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Bò Wagyu (A5, thái mỏng), Nước tương (Nhật, ủ 2 năm), Rượu Mirin (ngọt, nguyên chất), Gừng tươi"; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | Tách chuẩn thành 4 cụm nguyên liệu hoàn chỉnh, trả về đúng 2 cụm đầu nguyên vẹn dấu ngoặc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. SH-CONTRACT-0036 — Kiểm toán an toàn Regex khi ngoặc đơn mở nhưng quên đóng (`"200g Thịt bò (thái lát, 10g Muối, 5g Tiêu, 15ml Dầu"`) [SH-CONTRACT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0036 |
| 3 | **Tên kiểm thử** | Kiểm toán an toàn Regex khi ngoặc đơn mở nhưng quên đóng (`"200g Thịt bò (thái lát, 10g Muối, 5g Tiêu, 15ml Dầu"`) [SH-CONTRACT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: Unclosed `(` with commas; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | Unclosed `(` with commas; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | Không treo ReDoS và không ném lỗi; vì không có dấu `)` phía sau nên regex tách bình thường theo dấu phẩy và trả về 30% an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. SH-CONTRACT-0037 — Ưu tiên tách dòng khi văn bản có `>= 2` dòng và mỗi dòng lại chứa dấu phẩy (`splitCommaWhenSingleLine = true`) [SH-CONTRACT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0037 |
| 3 | **Tên kiểm thử** | Ưu tiên tách dòng khi văn bản có `>= 2` dòng và mỗi dòng lại chứa dấu phẩy (`splitCommaWhenSingleLine = true`) [SH-CONTRACT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Bơ, Bột\nMuối, Đường\nTrứng, Sữa\nKem, Vani"; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Bơ, Bột\nMuối, Đường\nTrứng, Sữa\nKem, Vani"; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | Điều kiện `lines.Length == 1` là `false`, nên hàm tách theo dòng (4 dòng -> giữ 2 dòng đầu `"Bơ, Bột\nMuối, Đường"`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. SH-CONTRACT-0038 — Một dòng có dấu phẩy thừa ở cuối nhưng chỉ có 1 mục thực (`"200g Bột mì,   "`) rơi xuống `TruncateTextToHalf` [SH-CONTRACT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0038 |
| 3 | **Tên kiểm thử** | Một dòng có dấu phẩy thừa ở cuối nhưng chỉ có 1 mục thực (`"200g Bột mì,   "`) rơi xuống `TruncateTextToHalf` [SH-CONTRACT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "200g Bột mì,   "; splitCommaWhenSingleLine = true. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "200g Bột mì,   "; splitCommaWhenSingleLine = true |
| 8 | **Kết quả mong đợi** | `commaParts.Length == 1 < 2`, chuyển xuống `TruncateTextToHalf("200g Bột mì,")` -> cắt từ an toàn `"200g..."`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. SH-CONTRACT-0039 — `TruncateTextToHalf(null)` và chuỗi khoảng trắng `"   \r\n "` trả về `""` [SH-CONTRACT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0039 |
| 3 | **Tên kiểm thử** | `TruncateTextToHalf(null)` và chuỗi khoảng trắng `"   \r\n "` trả về `""` [SH-CONTRACT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = null / whitespace. 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = null / whitespace |
| 8 | **Kết quả mong đợi** | Trả về `string.Empty`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. SH-CONTRACT-0040 — Đoạn văn gồm 4 câu cân đối kết thúc bằng `.`, `!`, `?`: giữ 2 câu đầu (`ratio` nằm trong `[0.15, 0.60]`) không thêm `...` [SH-CONTRACT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0040 |
| 3 | **Tên kiểm thử** | Đoạn văn gồm 4 câu cân đối kết thúc bằng `.`, `!`, `?`: giữ 2 câu đầu (`ratio` nằm trong `[0.15, 0.60]`) không thêm `...` [SH-CONTRACT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Làm nóng chảo gang ở lửa lớn! Áp chảo mặt da cá hồi trong 90 giây. Hạ lửa vừa và thêm bơ tỏi? Rưới bơ liên tục đến khi tâm đạt 52 độ C.". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Làm nóng chảo gang ở lửa lớn! Áp chảo mặt da cá hồi trong 90 giây. Hạ lửa vừa và thêm bơ tỏi? Rưới bơ liên tục đến khi tâm đạt 52 độ C." |
| 8 | **Kết quả mong đợi** | `sentences.Length == 4` -> lấy 2 câu đầu; tỷ lệ độ dài ~0.46 thuộc `[0.15, 0.60]` -> trả về đúng 2 câu đầu không kèm `...`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. SH-CONTRACT-0041 — Chốt chặn `ratio < 0.15`: câu 1 quá ngắn (`"Chú ý."`, 6 ký tự) so với câu 2 dài 200 ký tự -> tự chuyển sang cắt theo từ 30% + `...` [SH-CONTRACT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0041 |
| 3 | **Tên kiểm thử** | Chốt chặn `ratio < 0.15`: câu 1 quá ngắn (`"Chú ý."`, 6 ký tự) so với câu 2 dài 200 ký tự -> tự chuyển sang cắt theo từ 30% + `...` [SH-CONTRACT-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: Sentence 1 = "Chú ý." (6 chars) + Sentence 2 (200 chars). 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | Sentence 1 = "Chú ý." (6 chars) + Sentence 2 (200 chars) |
| 8 | **Kết quả mong đợi** | `Ceiling(2 * 0.3) = 1` câu cho `ratio = 6 / 207 = 0.029 < 0.15` -> từ chối kết quả quá cụt, chuyển sang cắt từ ~30% kèm `...`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. SH-CONTRACT-0042 — Chốt chặn chống lộ nội dung trả phí `ratio > 0.60`: câu 1 dài 240 ký tự, câu 2 dài 20 ký tự -> chuyển sang cắt từ 30% + `...` [SH-CONTRACT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0042 |
| 3 | **Tên kiểm thử** | Chốt chặn chống lộ nội dung trả phí `ratio > 0.60`: câu 1 dài 240 ký tự, câu 2 dài 20 ký tự -> chuyển sang cắt từ 30% + `...` [SH-CONTRACT-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: Sentence 1 (240 chars) + Sentence 2 (20 chars). 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | Sentence 1 (240 chars) + Sentence 2 (20 chars) |
| 8 | **Kết quả mong đợi** | `Ceiling(2 * 0.3) = 1` câu chiếm `240 / 261 = 91.9% > 60%` -> chốt chặn kích hoạt để KHÔNG làm lộ 92% bí quyết trả phí, ép cắt theo từ ở mức ~30% kèm `...`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. SH-CONTRACT-0043 — Biên chính xác `ratio == 0.15` và `ratio == 0.60` (ranh giới bao gồm `is >= 0.15 and <= 0.6`) [SH-CONTRACT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0043 |
| 3 | **Tên kiểm thử** | Biên chính xác `ratio == 0.15` và `ratio == 0.60` (ranh giới bao gồm `is >= 0.15 and <= 0.6`) [SH-CONTRACT-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: Constructed 2-sentence inputs yielding exact ratio 0.15 (15/100) and 0.60 (60/100). 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | Constructed 2-sentence inputs yielding exact ratio 0.15 (15/100) and 0.60 (60/100) |
| 8 | **Kết quả mong đợi** | Cả hai mốc biên `0.15` và `0.60` đều thỏa mãn điều kiện `>= 0.15 and <= 0.6` và trả về câu hoàn chỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. SH-CONTRACT-0044 — Văn bản 1 câu dài 10 từ không có dấu chấm câu: cắt theo tích lũy ký tự `Ceiling(len * 0.3)` và gắn `"..."` [SH-CONTRACT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0044 |
| 3 | **Tên kiểm thử** | Văn bản 1 câu dài 10 từ không có dấu chấm câu: cắt theo tích lũy ký tự `Ceiling(len * 0.3)` và gắn `"..."` [SH-CONTRACT-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Áp chảo thăn ngoại bò Wagyu với bơ lạt tỏi hương thảo". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Áp chảo thăn ngoại bò Wagyu với bơ lạt tỏi hương thảo" |
| 8 | **Kết quả mong đợi** | `sentences.Length == 1` -> tách 12 từ, cộng dồn độ dài chạm ngưỡng 30% tổng ký tự và nối `"..."` ở cuối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. SH-CONTRACT-0045 — Văn bản chỉ có đúng 1 từ dài không khoảng trắng (`words.Length < 2`): trả về nguyên từ không gắn `...` [SH-CONTRACT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0045 |
| 3 | **Tên kiểm thử** | Văn bản chỉ có đúng 1 từ dài không khoảng trắng (`words.Length < 2`): trả về nguyên từ không gắn `...` [SH-CONTRACT-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "   Caramelization   ". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "   Caramelization   " |
| 8 | **Kết quả mong đợi** | Trim khoảng trắng và trả về `"Caramelization"` (nhánh `if (words.Length < 2) return text;`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. SH-CONTRACT-0046 — Văn bản 2 từ trong đó từ đầu tiên đã dài hơn 70% tổng chuỗi: kẹp `splitWordCount = words.Length - 1 = 1` và gắn `...` [SH-CONTRACT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0046 |
| 3 | **Tên kiểm thử** | Văn bản 2 từ trong đó từ đầu tiên đã dài hơn 70% tổng chuỗi: kẹp `splitWordCount = words.Length - 1 = 1` và gắn `...` [SH-CONTRACT-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "SiêuBíQuyếtƯớpThịtĐặcBiệt Muối". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "SiêuBíQuyếtƯớpThịtĐặcBiệt Muối" |
| 8 | **Kết quả mong đợi** | Dù từ 1 đã vượt `targetCharIndex`, kẹp an toàn giữ từ 1 và ẩn từ 2: trả về `"SiêuBíQuyếtƯớpThịtĐặcBiệt..."`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. SH-CONTRACT-0047 — Văn bản 2 từ trong đó từ đầu ngắn chưa chạm 30% và vòng lặp lấy cả 2 từ: kẹp `splitWordCount >= words.Length` lùi về `1` từ! [SH-CONTRACT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0047 |
| 3 | **Tên kiểm thử** | Văn bản 2 từ trong đó từ đầu ngắn chưa chạm 30% và vòng lặp lấy cả 2 từ: kẹp `splitWordCount >= words.Length` lùi về `1` từ! [SH-CONTRACT-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Bơ NguyênChấtCôĐặcBíTruyền". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Bơ NguyênChấtCôĐặcBíTruyền" |
| 8 | **Kết quả mong đợi** | Vòng lặp chạy tới `i=1` làm `splitWordCount = 2 >= words.Length (2)` -> dòng 101-104 lùi `splitWordCount` về `1`, trả về `"Bơ..."` để không bao giờ lộ 100% văn bản 2 từ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. SH-CONTRACT-0048 — Chuẩn hóa nhiều khoảng trắng/tab/xuống dòng liên tiếp giữa các từ bằng `WhitespaceRegex` (`\s+`) khi fallback cắt từ [SH-CONTRACT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0048 |
| 3 | **Tên kiểm thử** | Chuẩn hóa nhiều khoảng trắng/tab/xuống dòng liên tiếp giữa các từ bằng `WhitespaceRegex` (`\s+`) khi fallback cắt từ [SH-CONTRACT-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Đun   sôi\t\tnước   dùng   gà   trong   vắt   không   bọt". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Đun   sôi\t\tnước   dùng   gà   trong   vắt   không   bọt" |
| 8 | **Kết quả mong đợi** | Các khoảng trắng thừa được chuẩn hóa thành đúng 1 dấu cách đơn `' '` trong phần preview kèm `...`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. SH-CONTRACT-0049 — Xử lý chữ viết tắt có dấu chấm (`"Dr. James đun 20 ph. Tắt bếp ngay!"`) trên `SentenceBoundaryRegex` `(?<=[.!?])\s+` [SH-CONTRACT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0049 |
| 3 | **Tên kiểm thử** | Xử lý chữ viết tắt có dấu chấm (`"Dr. James đun 20 ph. Tắt bếp ngay!"`) trên `SentenceBoundaryRegex` `(?<=[.!?])\s+` [SH-CONTRACT-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "Dr. James đun 20 ph. Tắt bếp ngay! Để nghỉ 5 phút.". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "Dr. James đun 20 ph. Tắt bếp ngay! Để nghỉ 5 phút." |
| 8 | **Kết quả mong đợi** | Regex tách tại mọi dấu `.!?` theo sau bởi khoảng trắng mà không văng lỗi, tỷ lệ hiển thị được kiểm soát an toàn bởi chốt `[0.15, 0.60]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. SH-CONTRACT-0050 — Tính trung lập với chuỗi chứa ký tự HTML/script: không biến đổi hay thực thi mã, chỉ cắt văn bản thuần [SH-CONTRACT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0050 |
| 3 | **Tên kiểm thử** | Tính trung lập với chuỗi chứa ký tự HTML/script: không biến đổi hay thực thi mã, chỉ cắt văn bản thuần [SH-CONTRACT-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng thuật toán trích xuất 30% nội dung xem trước miễn phí (`ContentPreviewSanitizer`) bảo vệ công thức/mẹo trả phí. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị dữ liệu văn bản đầu vào: rawText = "<b>Bước 1:</b> Chuẩn bị nguyên liệu. <b>Bước 2:</b> Nấu chậm 4 giờ. <b>Bước 3:</b> Trình bày đĩa.". 2) Gọi `ContentPreviewSanitizer.TruncateDelimitedListToHalf` hoặc `TruncateTextToHalf`. 3) Kiểm tra tỷ lệ nội dung hiển thị, dấu nối và việc ẩn phần nội dung trả phí còn lại. |
| 7 | **Dữ liệu để kiểm thử** | rawText = "<b>Bước 1:</b> Chuẩn bị nguyên liệu. <b>Bước 2:</b> Nấu chậm 4 giờ. <b>Bước 3:</b> Trình bày đĩa." |
| 8 | **Kết quả mong đợi** | Cắt đúng câu 1 `"<b>Bước 1:</b> Chuẩn bị nguyên liệu."` ổn định; việc escape XSS thuộc tầng render React/JSON. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. SH-CONTRACT-0051 — `RevenueSplit.CalculateSplit(10.00m)` cho gói `MONTHLY` ($10): chia chuẩn `Admin = 1.00m` (10%), `Chef = 9.00m` (90%) [SH-CONTRACT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0051 |
| 3 | **Tên kiểm thử** | `RevenueSplit.CalculateSplit(10.00m)` cho gói `MONTHLY` ($10): chia chuẩn `Admin = 1.00m` (10%), `Chef = 9.00m` (90%) [SH-CONTRACT-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 10.00m (AppConstants.Plans.MonthlyPrice). 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 10.00m (AppConstants.Plans.MonthlyPrice) |
| 8 | **Kết quả mong đợi** | Trả về `(AdminShare: 1.00m, ChefShare: 9.00m)`, tổng `1.00m + 9.00m == 10.00m`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. SH-CONTRACT-0052 — `RevenueSplit.CalculateSplit(100.00m)` cho gói `ANNUAL` ($100): chia chuẩn `Admin = 10.00m`, `Chef = 90.00m` [SH-CONTRACT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0052 |
| 3 | **Tên kiểm thử** | `RevenueSplit.CalculateSplit(100.00m)` cho gói `ANNUAL` ($100): chia chuẩn `Admin = 10.00m`, `Chef = 90.00m` [SH-CONTRACT-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 100.00m (AppConstants.Plans.AnnualPrice). 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 100.00m (AppConstants.Plans.AnnualPrice) |
| 8 | **Kết quả mong đợi** | Trả về `(AdminShare: 10.00m, ChefShare: 90.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. SH-CONTRACT-0053 — `CalculateSplit(0.00m)` với doanh thu bằng 0 trả về `(0.00m, 0.00m)` [SH-CONTRACT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0053 |
| 3 | **Tên kiểm thử** | `CalculateSplit(0.00m)` với doanh thu bằng 0 trả về `(0.00m, 0.00m)` [SH-CONTRACT-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 0.00m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 0.00m |
| 8 | **Kết quả mong đợi** | Trả về `(0.00m, 0.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. SH-CONTRACT-0054 — `CalculateSplit` kẹp doanh thu âm (`-50.00m` và `-0.01m`) về `(0.00m, 0.00m)` qua `Math.Max(0m, grossAmount)` [SH-CONTRACT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0054 |
| 3 | **Tên kiểm thử** | `CalculateSplit` kẹp doanh thu âm (`-50.00m` và `-0.01m`) về `(0.00m, 0.00m)` qua `Math.Max(0m, grossAmount)` [SH-CONTRACT-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = -50.00m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = -50.00m |
| 8 | **Kết quả mong đợi** | Không sinh hoa hồng âm; trả về `(0.00m, 0.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. SH-CONTRACT-0055 — Quy tắc làm tròn `MidpointRounding.AwayFromZero` tại điểm giữa nửa xu: `grossAmount = 0.05m` (`0.005m` -> `Admin = 0.01m`, `Chef = 0.04m`) [SH-CONTRACT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0055 |
| 3 | **Tên kiểm thử** | Quy tắc làm tròn `MidpointRounding.AwayFromZero` tại điểm giữa nửa xu: `grossAmount = 0.05m` (`0.005m` -> `Admin = 0.01m`, `Chef = 0.04m`) [SH-CONTRACT-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 0.05m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 0.05m |
| 8 | **Kết quả mong đợi** | `0.05 * 0.10 = 0.005` làm tròn `AwayFromZero` lên `0.01m` (khác banker's rounding `ToEven` ra `0.00m`), `ChefShare = 0.05 - 0.01 = 0.04m`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. SH-CONTRACT-0056 — Phân biệt rõ `AwayFromZero` với `ToEven` ở số lẻ `grossAmount = 0.25m` (`0.025m` -> `Admin = 0.03m`, `Chef = 0.22m`) [SH-CONTRACT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0056 |
| 3 | **Tên kiểm thử** | Phân biệt rõ `AwayFromZero` với `ToEven` ở số lẻ `grossAmount = 0.25m` (`0.025m` -> `Admin = 0.03m`, `Chef = 0.22m`) [SH-CONTRACT-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 0.25m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 0.25m |
| 8 | **Kết quả mong đợi** | Trả về `(0.03m, 0.22m)` và bảo toàn tuyệt đối tổng `0.03m + 0.22m == 0.25m`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. SH-CONTRACT-0057 — Làm tròn xuống dưới nửa xu: `grossAmount = 0.04m` (`0.004m` -> `Admin = 0.00m`, `Chef = 0.04m`) [SH-CONTRACT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0057 |
| 3 | **Tên kiểm thử** | Làm tròn xuống dưới nửa xu: `grossAmount = 0.04m` (`0.004m` -> `Admin = 0.00m`, `Chef = 0.04m`) [SH-CONTRACT-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 0.04m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 0.04m |
| 8 | **Kết quả mong đợi** | Trả về `(0.00m, 0.04m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. SH-CONTRACT-0058 — Bảo toàn từng xu (Zero Penny Drift) trên số lẻ bất đối xứng `33.33m` và biên lớn `99999.99m` [SH-CONTRACT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0058 |
| 3 | **Tên kiểm thử** | Bảo toàn từng xu (Zero Penny Drift) trên số lẻ bất đối xứng `33.33m` và biên lớn `99999.99m` [SH-CONTRACT-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: grossAmount = 33.33m & 99999.99m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | grossAmount = 33.33m & 99999.99m |
| 8 | **Kết quả mong đợi** | Với `33.33m` -> `(3.33m, 30.00m)`; với `99999.99m` -> `(10000.00m, 89999.99m)`; mọi trường hợp `AdminShare + ChefShare == grossAmount`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. SH-CONTRACT-0059 — `ResolveSplit` giữ nguyên tỷ lệ đã lưu trong DB khi hợp lệ (`gross = 100m, storedAdmin = 15m, storedChef = 85m`) [SH-CONTRACT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0059 |
| 3 | **Tên kiểm thử** | `ResolveSplit` giữ nguyên tỷ lệ đã lưu trong DB khi hợp lệ (`gross = 100m, storedAdmin = 15m, storedChef = 85m`) [SH-CONTRACT-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: gross=100.00m, storedAdmin=15.00m, storedChef=85.00m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | gross=100.00m, storedAdmin=15.00m, storedChef=85.00m |
| 8 | **Kết quả mong đợi** | Bảo toàn chính xác lịch sử kế toán đã chốt `(15.00m, 85.00m)` thay vì ghi đè bằng tỷ lệ 10/90 mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. SH-CONTRACT-0060 — `ResolveSplit` tự tính lại bằng `CalculateSplit` khi `storedAdminShare = null` hoặc `storedChefShare = null` [SH-CONTRACT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0060 |
| 3 | **Tên kiểm thử** | `ResolveSplit` tự tính lại bằng `CalculateSplit` khi `storedAdminShare = null` hoặc `storedChefShare = null` [SH-CONTRACT-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: Case A: (10m, null, 9m) \| Case B: (10m, 1m, null) \| Case C: (10m, null, null). 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | Case A: (10m, null, 9m) \| Case B: (10m, 1m, null) \| Case C: (10m, null, null) |
| 8 | **Kết quả mong đợi** | Cả 3 trường hợp đều fallback về `CalculateSplit(10m)` -> `(1.00m, 9.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. SH-CONTRACT-0061 — `ResolveSplit` từ chối dữ liệu lưu bị lệch tổng 1 xu (`1.00m + 8.99m != 10.00m`) và tự tính lại chuẩn [SH-CONTRACT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0061 |
| 3 | **Tên kiểm thử** | `ResolveSplit` từ chối dữ liệu lưu bị lệch tổng 1 xu (`1.00m + 8.99m != 10.00m`) và tự tính lại chuẩn [SH-CONTRACT-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: gross=10.00m, storedAdmin=1.00m, storedChef=8.99m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | gross=10.00m, storedAdmin=1.00m, storedChef=8.99m |
| 8 | **Kết quả mong đợi** | Do `1.00 + 8.99 == 9.99 != 10.00`, hàm bác bỏ cặp lưu lỗi và trả về `(1.00m, 9.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. SH-CONTRACT-0062 — `ResolveSplit` từ chối khoản chia âm gian lận dù tổng vẫn khớp (`storedAdmin = -5m, storedChef = 15m, gross = 10m`) [SH-CONTRACT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0062 |
| 3 | **Tên kiểm thử** | `ResolveSplit` từ chối khoản chia âm gian lận dù tổng vẫn khớp (`storedAdmin = -5m, storedChef = 15m, gross = 10m`) [SH-CONTRACT-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: gross=10.00m, storedAdmin=-5.00m, storedChef=15.00m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | gross=10.00m, storedAdmin=-5.00m, storedChef=15.00m |
| 8 | **Kết quả mong đợi** | Điều kiện `storedAdminShare.Value >= 0m` chặn lại và tính lại chuẩn `(1.00m, 9.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. SH-CONTRACT-0063 — `ResolveSplit` từ chối `grossAmount` âm ngay cả khi hai khoản lưu âm cộng lại khớp `grossAmount` [SH-CONTRACT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0063 |
| 3 | **Tên kiểm thử** | `ResolveSplit` từ chối `grossAmount` âm ngay cả khi hai khoản lưu âm cộng lại khớp `grossAmount` [SH-CONTRACT-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: gross=-10.00m, storedAdmin=-1.00m, storedChef=-9.00m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | gross=-10.00m, storedAdmin=-1.00m, storedChef=-9.00m |
| 8 | **Kết quả mong đợi** | Điều kiện `>= 0m` trả `false`, chuyển sang `CalculateSplit(-10m)` -> `(0.00m, 0.00m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. SH-CONTRACT-0064 — `ResolveSplit(0m, 0m, 0m)` chấp nhận bản ghi miễn phí 0 đồng hợp lệ [SH-CONTRACT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0064 |
| 3 | **Tên kiểm thử** | `ResolveSplit(0m, 0m, 0m)` chấp nhận bản ghi miễn phí 0 đồng hợp lệ [SH-CONTRACT-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: gross=0m, storedAdmin=0m, storedChef=0m. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | gross=0m, storedAdmin=0m, storedChef=0m |
| 8 | **Kết quả mong đợi** | Trả về `(0m, 0m)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. SH-CONTRACT-0065 — Bất biến hằng số tỷ lệ `AdminCommissionRate = 0.10m`, `ChefShareRate = 0.90m`, `10% + 90% == 100%` [SH-CONTRACT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0065 |
| 3 | **Tên kiểm thử** | Bất biến hằng số tỷ lệ `AdminCommissionRate = 0.10m`, `ChefShareRate = 0.90m`, `10% + 90% == 100%` [SH-CONTRACT-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: AppConstants.RevenueSplit constants. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | AppConstants.RevenueSplit constants |
| 8 | **Kết quả mong đợi** | `AdminCommissionRate + ChefShareRate == 1.00m` và `AdminCommissionPercentage + ChefSharePercentage == 100`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. SH-CONTRACT-0066 — Kiểm toán phân quyền `AppConstants.Roles` và `AppConstants.RoleGroups`: `TipCreators` cố ý loại trừ `CHEF` theo SRS! [SH-CONTRACT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0066 |
| 3 | **Tên kiểm thử** | Kiểm toán phân quyền `AppConstants.Roles` và `AppConstants.RoleGroups`: `TipCreators` cố ý loại trừ `CHEF` theo SRS! [SH-CONTRACT-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: Roles & RoleGroups constants. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | Roles & RoleGroups constants |
| 8 | **Kết quả mong đợi** | `Roles` gồm `ADMIN, CHEF, MEMBER, GUEST`; `ContentCreators == "ADMIN,CHEF,MEMBER"`, `EditorialChefs == "ADMIN,CHEF"`, riêng `TipCreators == "ADMIN,MEMBER"` (không có `CHEF`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. SH-CONTRACT-0067 — Bất biến hằng số gói hội viên `AppConstants.Plans` (`MONTHLY`/`ANNUAL`/`YEARLY`, `$10`/`$100`, `30`/`365` ngày) [SH-CONTRACT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0067 |
| 3 | **Tên kiểm thử** | Bất biến hằng số gói hội viên `AppConstants.Plans` (`MONTHLY`/`ANNUAL`/`YEARLY`, `$10`/`$100`, `30`/`365` ngày) [SH-CONTRACT-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: AppConstants.Plans. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | AppConstants.Plans |
| 8 | **Kết quả mong đợi** | `MonthlyPrice == 10.00m`, `AnnualPrice == 100.00m`, `MonthlyDurationDays == 30`, `AnnualDurationDays == 365`, hỗ trợ cả nhãn `ANNUAL` và `YEARLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. SH-CONTRACT-0068 — Bất biến hằng số `AppConstants.ContentTypes` (`Article`, `Video`, `Talkshow`, `Liveshow`) và `ContestTypes` (`RECIPE`, `TIP`) [SH-CONTRACT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0068 |
| 3 | **Tên kiểm thử** | Bất biến hằng số `AppConstants.ContentTypes` (`Article`, `Video`, `Talkshow`, `Liveshow`) và `ContestTypes` (`RECIPE`, `TIP`) [SH-CONTRACT-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: ContentTypes & ContestTypes. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | ContentTypes & ContestTypes |
| 8 | **Kết quả mong đợi** | Khớp chính xác kiểu chữ của cả 4 định dạng nội dung và 2 loại cuộc thi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. SH-CONTRACT-0069 — Bất biến 4 tên header định danh nội bộ `AppConstants.GatewayHeaders` đồng bộ giữa Gateway và Microservices [SH-CONTRACT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0069 |
| 3 | **Tên kiểm thử** | Bất biến 4 tên header định danh nội bộ `AppConstants.GatewayHeaders` đồng bộ giữa Gateway và Microservices [SH-CONTRACT-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: UserId, UserRole, UserEmail, SubscriptionActive. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | UserId, UserRole, UserEmail, SubscriptionActive |
| 8 | **Kết quả mong đợi** | Khớp chính xác `X-User-Id`, `X-User-Role`, `X-User-Email`, `X-Subscription-Active`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. SH-CONTRACT-0070 — Bất biến bộ hằng số hàng đợi VIP Pub/Sub `AppConstants.RabbitMq` [SH-CONTRACT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0070 |
| 3 | **Tên kiểm thử** | Bất biến bộ hằng số hàng đợi VIP Pub/Sub `AppConstants.RabbitMq` [SH-CONTRACT-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy tắc tài chính chia doanh thu 10%/90% và bộ hằng số kiến trúc toàn hệ thống trong `AppConstants`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc hằng số hoặc truyền bộ tham số tài chính: ChefRecipePubSubExchange & 3 VIP/Audit queues. 2) Thực thi `CalculateSplit` / `ResolveSplit` hoặc đối chiếu giá trị hằng. 3) Kiểm tra bất biến tổng tiền, làm tròn đến 2 chữ số thập phân và quy ước phân quyền. |
| 7 | **Dữ liệu để kiểm thử** | ChefRecipePubSubExchange & 3 VIP/Audit queues |
| 8 | **Kết quả mong đợi** | Khớp `jamesthew.chef.recipe.pubsub`, `jamesthew.vip.web-notif.queue`, `jamesthew.vip.email-notif.queue`, `jamesthew.chef.audit.queue`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. SH-CONTRACT-0071 — `ApiResponse<T>.Ok(data)` gán mặc định `Success = true`, `Message = "Success"`, `Timestamp` chuẩn UTC [SH-CONTRACT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0071 |
| 3 | **Tên kiểm thử** | `ApiResponse<T>.Ok(data)` gán mặc định `Success = true`, `Message = "Success"`, `Timestamp` chuẩn UTC [SH-CONTRACT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<string>.Ok('atelier-ok'). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<string>.Ok('atelier-ok') |
| 8 | **Kết quả mong đợi** | `Success == true`, `Message == "Success"`, `Data == "atelier-ok"`, `Timestamp.Kind == DateTimeKind.Utc`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. SH-CONTRACT-0072 — `ApiResponse<T>.Ok(data, customMessage)` bảo toàn thông điệp thành công tùy chỉnh [SH-CONTRACT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0072 |
| 3 | **Tên kiểm thử** | `ApiResponse<T>.Ok(data, customMessage)` bảo toàn thông điệp thành công tùy chỉnh [SH-CONTRACT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<int>.Ok(501, 'Tạo công thức thành công'). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<int>.Ok(501, 'Tạo công thức thành công') |
| 8 | **Kết quả mong đợi** | `Success == true`, `Message == "Tạo công thức thành công"`, `Data == 501`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. SH-CONTRACT-0073 — `ApiResponse<object?>.Ok(null)` cho phép phản hồi thành công không kèm payload dữ liệu (200 OK sau lệnh xóa/cập nhật) [SH-CONTRACT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0073 |
| 3 | **Tên kiểm thử** | `ApiResponse<object?>.Ok(null)` cho phép phản hồi thành công không kèm payload dữ liệu (200 OK sau lệnh xóa/cập nhật) [SH-CONTRACT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<object?>.Ok(null, 'Deleted'). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<object?>.Ok(null, 'Deleted') |
| 8 | **Kết quả mong đợi** | `Success == true`, `Data == null`, không ném ngoại lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. SH-CONTRACT-0074 — `ApiResponse<T>.Fail(message)` trên kiểu tham chiếu gán `Success = false` và `Data = null` [SH-CONTRACT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0074 |
| 3 | **Tên kiểm thử** | `ApiResponse<T>.Fail(message)` trên kiểu tham chiếu gán `Success = false` và `Data = null` [SH-CONTRACT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<UserClaimsDto>.Fail('Unauthorized'). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<UserClaimsDto>.Fail('Unauthorized') |
| 8 | **Kết quả mong đợi** | `Success == false`, `Message == "Unauthorized"`, `Data == null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. SH-CONTRACT-0075 — `ApiResponse<int>.Fail(message)` trên kiểu giá trị (value type) gán `Success = false` và `Data = 0` (`default(int)`) [SH-CONTRACT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0075 |
| 3 | **Tên kiểm thử** | `ApiResponse<int>.Fail(message)` trên kiểu giá trị (value type) gán `Success = false` và `Data = 0` (`default(int)`) [SH-CONTRACT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<int>.Fail('Not found'). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<int>.Fail('Not found') |
| 8 | **Kết quả mong đợi** | `Success == false`, `Data == 0`, `Timestamp` được gán UTC hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. SH-CONTRACT-0076 — Round-trip JSON `ApiResponse<PagedResult<string>>` qua `JsonSerializerDefaults.Web` (camelCase cho React frontend) [SH-CONTRACT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0076 |
| 3 | **Tên kiểm thử** | Round-trip JSON `ApiResponse<PagedResult<string>>` qua `JsonSerializerDefaults.Web` (camelCase cho React frontend) [SH-CONTRACT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: ApiResponse<PagedResult<string>>.Ok(pagedResult). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | ApiResponse<PagedResult<string>>.Ok(pagedResult) |
| 8 | **Kết quả mong đợi** | JSON xuất đúng các khóa `success`, `message`, `data.items`, `data.totalPages`, `timestamp` và giải tuần tự ngược không mất trường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/ApiResponse.cs; shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. SH-CONTRACT-0077 — Trạng thái khởi tạo mặc định `new PagedResult<T>()`: `Items` khác null (`[]`) và `TotalPages == 0` không chia cho 0 [SH-CONTRACT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0077 |
| 3 | **Tên kiểm thử** | Trạng thái khởi tạo mặc định `new PagedResult<T>()`: `Items` khác null (`[]`) và `TotalPages == 0` không chia cho 0 [SH-CONTRACT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: new PagedResult<string>(). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | new PagedResult<string>() |
| 8 | **Kết quả mong đợi** | `Items` là chuỗi rỗng không null, `TotalCount == 0`, `PageSize == 0`, `TotalPages == 0`, `HasPreviousPage == false`, `HasNextPage == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. SH-CONTRACT-0078 — `PagedResult<T>.TotalPages` khi phép chia chẵn (`TotalCount = 50, PageSize = 10` -> `TotalPages = 5`) [SH-CONTRACT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0078 |
| 3 | **Tên kiểm thử** | `PagedResult<T>.TotalPages` khi phép chia chẵn (`TotalCount = 50, PageSize = 10` -> `TotalPages = 5`) [SH-CONTRACT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: TotalCount=50, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | TotalCount=50, PageSize=10 |
| 8 | **Kết quả mong đợi** | `TotalPages == 5`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. SH-CONTRACT-0079 — `PagedResult<T>.TotalPages` làm tròn lên `Math.Ceiling` khi có số dư (`TotalCount = 51, PageSize = 10` -> `6`; `1 / 50` -> `1`) [SH-CONTRACT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0079 |
| 3 | **Tên kiểm thử** | `PagedResult<T>.TotalPages` làm tròn lên `Math.Ceiling` khi có số dư (`TotalCount = 51, PageSize = 10` -> `6`; `1 / 50` -> `1`) [SH-CONTRACT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: Case A: 51/10 \| Case B: 1/50. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | Case A: 51/10 \| Case B: 1/50 |
| 8 | **Kết quả mong đợi** | Case A `TotalPages == 6`; Case B `TotalPages == 1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. SH-CONTRACT-0080 — Chốt chặn chống `DivideByZeroException` khi `PageSize = 0` hoặc `PageSize = -10` dù `TotalCount = 100` [SH-CONTRACT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0080 |
| 3 | **Tên kiểm thử** | Chốt chặn chống `DivideByZeroException` khi `PageSize = 0` hoặc `PageSize = -10` dù `TotalCount = 100` [SH-CONTRACT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: TotalCount=100, PageSize=0 và PageSize=-10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | TotalCount=100, PageSize=0 và PageSize=-10 |
| 8 | **Kết quả mong đợi** | Điều kiện `PageSize > 0` trả `false` -> `TotalPages == 0` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. SH-CONTRACT-0081 — Danh sách rỗng với `PageSize` dương (`TotalCount = 0, PageIndex = 1, PageSize = 20`): `TotalPages = 0`, không có trang trước/sau [SH-CONTRACT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0081 |
| 3 | **Tên kiểm thử** | Danh sách rỗng với `PageSize` dương (`TotalCount = 0, PageIndex = 1, PageSize = 20`): `TotalPages = 0`, không có trang trước/sau [SH-CONTRACT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: TotalCount=0, PageIndex=1, PageSize=20. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | TotalCount=0, PageIndex=1, PageSize=20 |
| 8 | **Kết quả mong đợi** | `TotalPages == 0`, `HasPreviousPage == false` (`1 > 1` sai), `HasNextPage == false` (`1 < 0` sai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. SH-CONTRACT-0082 — Điều hướng tại trang đầu tiên (`PageIndex = 1, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0082 |
| 3 | **Tên kiểm thử** | Điều hướng tại trang đầu tiên (`PageIndex = 1, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: PageIndex=1, TotalCount=25, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | PageIndex=1, TotalCount=25, PageSize=10 |
| 8 | **Kết quả mong đợi** | `HasPreviousPage == false`, `HasNextPage == true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. SH-CONTRACT-0083 — Điều hướng tại trang giữa (`PageIndex = 2, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0083 |
| 3 | **Tên kiểm thử** | Điều hướng tại trang giữa (`PageIndex = 2, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: PageIndex=2, TotalCount=25, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | PageIndex=2, TotalCount=25, PageSize=10 |
| 8 | **Kết quả mong đợi** | `HasPreviousPage == true`, `HasNextPage == true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. SH-CONTRACT-0084 — Điều hướng tại trang cuối cùng (`PageIndex = 3, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0084 |
| 3 | **Tên kiểm thử** | Điều hướng tại trang cuối cùng (`PageIndex = 3, TotalCount = 25, PageSize = 10` -> `TotalPages = 3`) [SH-CONTRACT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: PageIndex=3, TotalCount=25, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | PageIndex=3, TotalCount=25, PageSize=10 |
| 8 | **Kết quả mong đợi** | `HasPreviousPage == true`, `HasNextPage == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. SH-CONTRACT-0085 — Kết quả gói gọn trong duy nhất 1 trang (`PageIndex = 1, TotalCount = 8, PageSize = 10` -> `TotalPages = 1`) [SH-CONTRACT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0085 |
| 3 | **Tên kiểm thử** | Kết quả gói gọn trong duy nhất 1 trang (`PageIndex = 1, TotalCount = 8, PageSize = 10` -> `TotalPages = 1`) [SH-CONTRACT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: PageIndex=1, TotalCount=8, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | PageIndex=1, TotalCount=8, PageSize=10 |
| 8 | **Kết quả mong đợi** | `HasPreviousPage == false`, `HasNextPage == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. SH-CONTRACT-0086 — Kiểm toán biên `PageIndex` vượt quá `TotalPages` (`PageIndex = 5, TotalPages = 2`): `HasPreviousPage = true`, `HasNextPage = false` [SH-CONTRACT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0086 |
| 3 | **Tên kiểm thử** | Kiểm toán biên `PageIndex` vượt quá `TotalPages` (`PageIndex = 5, TotalPages = 2`): `HasPreviousPage = true`, `HasNextPage = false` [SH-CONTRACT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: PageIndex=5, TotalCount=15, PageSize=10. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | PageIndex=5, TotalCount=15, PageSize=10 |
| 8 | **Kết quả mong đợi** | `TotalPages == 2`, `HasPreviousPage == true` (`5 > 1`), `HasNextPage == false` (`5 < 2` sai). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/PagedResult.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. SH-CONTRACT-0087 — Mặc định an toàn tối thiểu đặc quyền (Fail-Closed Guest) của `new UserClaimsDto()` [SH-CONTRACT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0087 |
| 3 | **Tên kiểm thử** | Mặc định an toàn tối thiểu đặc quyền (Fail-Closed Guest) của `new UserClaimsDto()` [SH-CONTRACT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: new UserClaimsDto(). 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | new UserClaimsDto() |
| 8 | **Kết quả mong đợi** | `UserId == null`, `Email == ""`, `Role == "GUEST"`, `IsSubscriptionActive == false`, `SubscriptionEnd == null` (không bao giờ mặc định quyền Member/Admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/UserClaimsDto.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. SH-CONTRACT-0088 — Ánh xạ đầy đủ và round-trip JSON của `UserClaimsDto` cho hội viên VIP đang hoạt động [SH-CONTRACT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0088 |
| 3 | **Tên kiểm thử** | Ánh xạ đầy đủ và round-trip JSON của `UserClaimsDto` cho hội viên VIP đang hoạt động [SH-CONTRACT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng DTO phản hồi chuẩn, toán học phân trang và mô hình định danh người dùng dùng chung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo đối tượng DTO với tham số kiểm thử: UserId=42, Email='vip@qa.test', Role='MEMBER', IsSubscriptionActive=true, SubscriptionEnd=2027-07-01Z. 2) Đọc các thuộc tính tính toán hoặc thực hiện tuần tự hóa JSON. 3) Đối chiếu với bất biến hợp đồng API chung. |
| 7 | **Dữ liệu để kiểm thử** | UserId=42, Email='vip@qa.test', Role='MEMBER', IsSubscriptionActive=true, SubscriptionEnd=2027-07-01Z |
| 8 | **Kết quả mong đợi** | Tuần tự hóa và giải tuần tự giữ nguyên đủ 5 trường định danh và hạn gói UTC. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Common/UserClaimsDto.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. SH-CONTRACT-0089 — `BillingCheckoutRequest` hợp lệ đầy đủ các trường vượt qua `Validator.TryValidateObject(..., validateAllProperties: true)` [SH-CONTRACT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0089 |
| 3 | **Tên kiểm thử** | `BillingCheckoutRequest` hợp lệ đầy đủ các trường vượt qua `Validator.TryValidateObject(..., validateAllProperties: true)` [SH-CONTRACT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: UserId=1, Email='qa@atelier.test', FullName='Nguyen Van A', PlanType='MONTHLY', CardHolderName='NGUYEN VAN A', CardNumber='4111111111111111', ExpiryDate='12/29', Cvv='123'. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | UserId=1, Email='qa@atelier.test', FullName='Nguyen Van A', PlanType='MONTHLY', CardHolderName='NGUYEN VAN A', CardNumber='4111111111111111', ExpiryDate='12/29', Cvv='123' |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `true` với `0` lỗi `ValidationResult`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. SH-CONTRACT-0090 — `BillingCheckoutRequest.UserId` bằng `0` (mặc định khi khuyết JSON) hoặc âm `-1` bị chặn bởi `[Range(1, int.MaxValue)]` [SH-CONTRACT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0090 |
| 3 | **Tên kiểm thử** | `BillingCheckoutRequest.UserId` bằng `0` (mặc định khi khuyết JSON) hoặc âm `-1` bị chặn bởi `[Range(1, int.MaxValue)]` [SH-CONTRACT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: UserId = 0 và UserId = -1. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | UserId = 0 và UserId = -1 |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false`, báo lỗi validation trên thành viên `UserId`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. SH-CONTRACT-0091 — `BillingCheckoutRequest.UserId` ở biên cực đại `int.MaxValue` (`2147483647`) được chấp nhận [SH-CONTRACT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0091 |
| 3 | **Tên kiểm thử** | `BillingCheckoutRequest.UserId` ở biên cực đại `int.MaxValue` (`2147483647`) được chấp nhận [SH-CONTRACT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: UserId = 2147483647 (các trường khác hợp lệ). 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | UserId = 2147483647 (các trường khác hợp lệ) |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. SH-CONTRACT-0092 — `BillingCheckoutRequest.Email` rỗng hoặc sai định dạng (`"invalid-email"`) bị chặn bởi `[Required, EmailAddress]` [SH-CONTRACT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0092 |
| 3 | **Tên kiểm thử** | `BillingCheckoutRequest.Email` rỗng hoặc sai định dạng (`"invalid-email"`) bị chặn bởi `[Required, EmailAddress]` [SH-CONTRACT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Case A: Email="" \| Case B: Email="invalid-email". 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Case A: Email="" \| Case B: Email="invalid-email" |
| 8 | **Kết quả mong đợi** | Cả hai trường hợp đều trả về `false` kèm lỗi trên trường `Email`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. SH-CONTRACT-0093 — Biên độ dài `BillingCheckoutRequest.Email`: `150` ký tự được nhận, `151` ký tự bị chặn bởi `[StringLength(150)]` [SH-CONTRACT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0093 |
| 3 | **Tên kiểm thử** | Biên độ dài `BillingCheckoutRequest.Email`: `150` ký tự được nhận, `151` ký tự bị chặn bởi `[StringLength(150)]` [SH-CONTRACT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Email 150 chars (`a...a@qa.test`) vs 151 chars. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Email 150 chars (`a...a@qa.test`) vs 151 chars |
| 8 | **Kết quả mong đợi** | 150 ký tự hợp lệ (`true`); 151 ký tự thất bại (`false`) trên trường `Email`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. SH-CONTRACT-0094 — Biên độ dài `BillingCheckoutRequest.FullName`: rỗng bị chặn, `100` ký tự hợp lệ, `101` ký tự bị chặn [SH-CONTRACT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0094 |
| 3 | **Tên kiểm thử** | Biên độ dài `BillingCheckoutRequest.FullName`: rỗng bị chặn, `100` ký tự hợp lệ, `101` ký tự bị chặn [SH-CONTRACT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: FullName = '' vs 100 chars vs 101 chars. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | FullName = '' vs 100 chars vs 101 chars |
| 8 | **Kết quả mong đợi** | `''` và `101` ký tự thất bại; `100` ký tự thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. SH-CONTRACT-0095 — Biên độ dài `PlanType` trên cả 3 request DTO: rỗng bị chặn, `10` ký tự hợp lệ (`"MONTHLY"`/`"ANNUAL"`), `11` ký tự bị chặn [SH-CONTRACT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0095 |
| 3 | **Tên kiểm thử** | Biên độ dài `PlanType` trên cả 3 request DTO: rỗng bị chặn, `10` ký tự hợp lệ (`"MONTHLY"`/`"ANNUAL"`), `11` ký tự bị chặn [SH-CONTRACT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: PlanType = '' vs 'MONTHLY' vs '12345678901' (11 chars). 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | PlanType = '' vs 'MONTHLY' vs '12345678901' (11 chars) |
| 8 | **Kết quả mong đợi** | `''` và `11` ký tự thất bại bởi `[Required, StringLength(10)]`; `<= 10` ký tự thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. SH-CONTRACT-0096 — Biên độ dài `CardHolderName` (`max 100`), `CardNumber` (`max 32`) và `ExpiryDate` (`max 10`) trên `BillingCheckoutRequest` [SH-CONTRACT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0096 |
| 3 | **Tên kiểm thử** | Biên độ dài `CardHolderName` (`max 100`), `CardNumber` (`max 32`) và `ExpiryDate` (`max 10`) trên `BillingCheckoutRequest` [SH-CONTRACT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: CardHolderName=101 chars \| CardNumber=33 chars \| ExpiryDate=11 chars. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | CardHolderName=101 chars \| CardNumber=33 chars \| ExpiryDate=11 chars |
| 8 | **Kết quả mong đợi** | Từng trường vượt ngưỡng đều bị `Validator.TryValidateObject` từ chối chính xác theo tên thuộc tính. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. SH-CONTRACT-0097 — Biên dưới `Cvv`: rỗng `""` và 2 ký tự `"12"` bị từ chối bởi `[Required, StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0097 |
| 3 | **Tên kiểm thử** | Biên dưới `Cvv`: rỗng `""` và 2 ký tự `"12"` bị từ chối bởi `[Required, StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Cvv = "" và Cvv = "12". 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Cvv = "" và Cvv = "12" |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false` cho cả hai giá trị dưới 3 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. SH-CONTRACT-0098 — Biên hợp lệ `Cvv`: 3 ký tự (`"123"` Visa/Mastercard) và 4 ký tự (`"1234"` Amex) đều được chấp nhận [SH-CONTRACT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0098 |
| 3 | **Tên kiểm thử** | Biên hợp lệ `Cvv`: 3 ký tự (`"123"` Visa/Mastercard) và 4 ký tự (`"1234"` Amex) đều được chấp nhận [SH-CONTRACT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Cvv = "123" và Cvv = "1234". 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Cvv = "123" và Cvv = "1234" |
| 8 | **Kết quả mong đợi** | Cả hai độ dài 3 và 4 đều vượt qua DataAnnotations (`true`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. SH-CONTRACT-0099 — Biên trên `Cvv`: 5 ký tự (`"12345"`) bị từ chối bởi `[StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0099 |
| 3 | **Tên kiểm thử** | Biên trên `Cvv`: 5 ký tự (`"12345"`) bị từ chối bởi `[StringLength(4, MinimumLength = 3)]` [SH-CONTRACT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Cvv = "12345". 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Cvv = "12345" |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false` trên trường `Cvv`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. SH-CONTRACT-0100 — Kiểm toán Senior QA: `Cvv = "abcd"` và `CardNumber = "not-digits"` vượt qua lớp DTO `[StringLength]` do chưa gắn `[RegularExpression]` [SH-CONTRACT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0100 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: `Cvv = "abcd"` và `CardNumber = "not-digits"` vượt qua lớp DTO `[StringLength]` do chưa gắn `[RegularExpression]` [SH-CONTRACT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: CardNumber = "abcd-efgh", Cvv = "abcd". 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | CardNumber = "abcd-efgh", Cvv = "abcd" |
| 8 | **Kết quả mong đợi** | Lớp DTO `Shared.Contracts` chấp nhận độ dài chuỗi; ghi nhận rõ trách nhiệm kiểm tra chữ số/Luhn/hạn thẻ nằm ở `PaymentService` validator phía sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. SH-CONTRACT-0101 — Thiết kế chống giả mạo định danh (Anti-IDOR) trên `CreateSubscriptionCheckoutRequest`: cố ý KHÔNG có thuộc tính `UserId` và `Email` [SH-CONTRACT-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0101 |
| 3 | **Tên kiểm thử** | Thiết kế chống giả mạo định danh (Anti-IDOR) trên `CreateSubscriptionCheckoutRequest`: cố ý KHÔNG có thuộc tính `UserId` và `Email` [SH-CONTRACT-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Reflection inspect properties of `CreateSubscriptionCheckoutRequest`. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Reflection inspect properties of `CreateSubscriptionCheckoutRequest` |
| 8 | **Kết quả mong đợi** | DTO chỉ có đúng 5 thuộc tính (`PlanType`, `CardHolderName`, `CardNumber`, `ExpiryDate`, `Cvv`); client đã đăng nhập không thể bơm `userId` của người khác vào body! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. SH-CONTRACT-0102 — Xác thực đầy đủ 5 trường bắt buộc của `CreateSubscriptionCheckoutRequest` với `Validator.TryValidateObject` [SH-CONTRACT-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0102 |
| 3 | **Tên kiểm thử** | Xác thực đầy đủ 5 trường bắt buộc của `CreateSubscriptionCheckoutRequest` với `Validator.TryValidateObject` [SH-CONTRACT-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Valid 5 fields vs empty fields on `CreateSubscriptionCheckoutRequest`. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Valid 5 fields vs empty fields on `CreateSubscriptionCheckoutRequest` |
| 8 | **Kết quả mong đợi** | Hợp lệ trả `true`; bỏ trống cả 5 trường trả `false` với đủ 5 `ValidationResult`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. SH-CONTRACT-0103 — `PaymentChargeRequest.Amount` bằng `0m` (mặc định khi bỏ sót) hoặc âm `-10.00m` bị chặn bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0103 |
| 3 | **Tên kiểm thử** | `PaymentChargeRequest.Amount` bằng `0m` (mặc định khi bỏ sót) hoặc âm `-10.00m` bị chặn bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Amount = 0m và Amount = -10.00m. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Amount = 0m và Amount = -10.00m |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false` trên trường `Amount`, ngăn giao dịch 0 đồng hoặc hoàn tiền âm trái phép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. SH-CONTRACT-0104 — `PaymentChargeRequest.Amount` dưới ngưỡng 1 xu (`0.009m`) bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0104 |
| 3 | **Tên kiểm thử** | `PaymentChargeRequest.Amount` dưới ngưỡng 1 xu (`0.009m`) bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Amount = 0.009m. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Amount = 0.009m |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. SH-CONTRACT-0105 — Biên hợp lệ tối thiểu và tối đa của `PaymentChargeRequest.Amount`: `0.01m` và `100000m` được chấp nhận [SH-CONTRACT-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0105 |
| 3 | **Tên kiểm thử** | Biên hợp lệ tối thiểu và tối đa của `PaymentChargeRequest.Amount`: `0.01m` và `100000m` được chấp nhận [SH-CONTRACT-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Case A: Amount = 0.01m \| Case B: Amount = 100000m. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Case A: Amount = 0.01m \| Case B: Amount = 100000m |
| 8 | **Kết quả mong đợi** | Cả hai giá trị biên đều trả về `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. SH-CONTRACT-0106 — Biên vượt trần `PaymentChargeRequest.Amount = 100000.01m` bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0106 |
| 3 | **Tên kiểm thử** | Biên vượt trần `PaymentChargeRequest.Amount = 100000.01m` bị từ chối bởi `[Range(0.01, 100000)]` [SH-CONTRACT-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Amount = 100000.01m. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Amount = 100000.01m |
| 8 | **Kết quả mong đợi** | `TryValidateObject` trả về `false` trên trường `Amount`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. SH-CONTRACT-0107 — `PaymentChargeRequest.SubscriptionId` (`Guid?`) chấp nhận cả `null` (đăng ký mới) lẫn `Guid` hợp lệ (gia hạn) [SH-CONTRACT-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0107 |
| 3 | **Tên kiểm thử** | `PaymentChargeRequest.SubscriptionId` (`Guid?`) chấp nhận cả `null` (đăng ký mới) lẫn `Guid` hợp lệ (gia hạn) [SH-CONTRACT-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: SubscriptionId = null vs Guid.NewGuid(). 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | SubscriptionId = null vs Guid.NewGuid() |
| 8 | **Kết quả mong đợi** | Cả hai trạng thái đều hợp lệ (`true`) và giữ nguyên giá trị qua JSON round-trip. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. SH-CONTRACT-0108 — Hợp đồng bảo mật PCI-DSS trên `PaymentChargeResultDto` và `BillingPaymentDto`: chỉ chứa `CardLast4`, tuyệt đối KHÔNG có `CardNumber` hay `Cvv` [SH-CONTRACT-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0108 |
| 3 | **Tên kiểm thử** | Hợp đồng bảo mật PCI-DSS trên `PaymentChargeResultDto` và `BillingPaymentDto`: chỉ chứa `CardLast4`, tuyệt đối KHÔNG có `CardNumber` hay `Cvv` [SH-CONTRACT-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: Reflection & JSON serialization of `PaymentChargeResultDto` and `BillingPaymentDto`. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | Reflection & JSON serialization of `PaymentChargeResultDto` and `BillingPaymentDto` |
| 8 | **Kết quả mong đợi** | `PaymentChargeResultDto` chỉ phơi bày `CardLast4`; không tồn tại thuộc tính PAN đầy đủ hay CVV trên bất kỳ response DTO nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. SH-CONTRACT-0109 — Tương thích ngược tham số mặc định `AdminShareAmount = null, ChefShareAmount = null` và `LegacySourcePaymentId` trên `InternalBillingPaymentDto` [SH-CONTRACT-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0109 |
| 3 | **Tên kiểm thử** | Tương thích ngược tham số mặc định `AdminShareAmount = null, ChefShareAmount = null` và `LegacySourcePaymentId` trên `InternalBillingPaymentDto` [SH-CONTRACT-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: JSON cũ không chứa `adminShareAmount`/`chefShareAmount` giải tuần tự vào `InternalBillingPaymentDto`. 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | JSON cũ không chứa `adminShareAmount`/`chefShareAmount` giải tuần tự vào `InternalBillingPaymentDto` |
| 8 | **Kết quả mong đợi** | Giải tuần tự thành công với `AdminShareAmount == null`, `ChefShareAmount == null` để `AppConstants.RevenueSplit.ResolveSplit` tự tính bù 10%/90%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. SH-CONTRACT-0110 — Bất biến `init`-only và record value equality trên `BillingSubscriptionDto` [SH-CONTRACT-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | SH-CONTRACT-0110 |
| 3 | **Tên kiểm thử** | Bất biến `init`-only và record value equality trên `BillingSubscriptionDto` [SH-CONTRACT-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ràng buộc DataAnnotations, thiết kế chống IDOR/rò rỉ thẻ PCI và tính tương thích JSON của nhóm `BillingDtos`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo thực thể DTO Billing/Payment với dữ liệu kiểm thử: new BillingSubscriptionDto(42, 'ANNUAL', 100m, startUtc, endUtc, IsActive: true). 2) Thực thi `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)` hoặc kiểm tra cấu trúc reflection/JSON. 3) Đối chiếu danh sách lỗi validation và các thuộc tính đầu ra. |
| 7 | **Dữ liệu để kiểm thử** | new BillingSubscriptionDto(42, 'ANNUAL', 100m, startUtc, endUtc, IsActive: true) |
| 8 | **Kết quả mong đợi** | Hai bản ghi cùng giá trị bằng nhau theo `==`, tuần tự hóa chuẩn sang JSON cho API `/api/billing/subscription`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/DTOs/Billing/BillingDtos.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |
