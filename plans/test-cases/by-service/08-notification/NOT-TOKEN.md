# NOT-TOKEN — Cấu hình Web Push, Đăng ký/Hủy FCM Device Token & Multicast Dispatcher

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** `GET /api/notifications/push-config`, `POST /api/notifications/device-tokens`, `DELETE /api/notifications/device-tokens` (`?token=` & JSON body), `FirebasePushDispatcher.DispatchAsync`, `FirebaseAdminMessagingTransport.BuildMessages`
- **Mã nguồn đối chiếu:** `services/notification/Controllers/NotificationsController.cs`, `services/notification/Services/NotificationApplicationService.cs`, `services/notification/Services/FirebasePushDispatcher.cs`
- **Fixture chuẩn:** Bảng `NotificationDeviceTokens` có unique index `IX_NotificationDeviceTokens_Token`; stub `IFirebaseMessagingTransport` giả lập lô 500 token (`MaxMulticastBatchSize = 500`) và mã lỗi `Unregistered`, `InvalidArgument`, `SenderIdMismatch`, `Unavailable`.
- **Tổng số test case:** **200** (`Critical`: 47 · `Major`: 108 · `Minor`: 45)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-TOKEN-0001` | GET /api/notifications/push-config — Khách ẩn danh (Guest) lấy cấu hình đầy đủ 7 trường Firebase Web [NOT-TOKEN-0001] | Critical | Untested |
| 2 | `NOT-TOKEN-0002` | GET /api/notifications/push-config — Member còn hạn lấy push-config [NOT-TOKEN-0002] | Major | Untested |
| 3 | `NOT-TOKEN-0003` | GET /api/notifications/push-config — Member hết hạn lấy push-config [NOT-TOKEN-0003] | Minor | Untested |
| 4 | `NOT-TOKEN-0004` | GET /api/notifications/push-config — Admin lấy push-config [NOT-TOKEN-0004] | Minor | Untested |
| 5 | `NOT-TOKEN-0005` | GET /api/notifications/push-config — Chef lấy push-config [NOT-TOKEN-0005] | Minor | Untested |
| 6 | `NOT-TOKEN-0006` | GET /api/notifications/push-config — Cấu hình rỗng hoàn toàn (chưa khai báo Firebase:Web) [NOT-TOKEN-0006] | Critical | Untested |
| 7 | `NOT-TOKEN-0007` | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ApiKey [NOT-TOKEN-0007] | Major | Untested |
| 8 | `NOT-TOKEN-0008` | GET /api/notifications/push-config — Firebase:Web:ApiKey chỉ chứa khoảng trắng [NOT-TOKEN-0008] | Major | Untested |
| 9 | `NOT-TOKEN-0009` | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ProjectId [NOT-TOKEN-0009] | Major | Untested |
| 10 | `NOT-TOKEN-0010` | GET /api/notifications/push-config — Firebase:Web:ProjectId chỉ chứa khoảng trắng [NOT-TOKEN-0010] | Minor | Untested |
| 11 | `NOT-TOKEN-0011` | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:MessagingSenderId [NOT-TOKEN-0011] | Major | Untested |
| 12 | `NOT-TOKEN-0012` | GET /api/notifications/push-config — Firebase:Web:MessagingSenderId chỉ chứa khoảng trắng [NOT-TOKEN-0012] | Minor | Untested |
| 13 | `NOT-TOKEN-0013` | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:AppId [NOT-TOKEN-0013] | Major | Untested |
| 14 | `NOT-TOKEN-0014` | GET /api/notifications/push-config — Firebase:Web:AppId chỉ chứa khoảng trắng [NOT-TOKEN-0014] | Minor | Untested |
| 15 | `NOT-TOKEN-0015` | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:VapidKey [NOT-TOKEN-0015] | Major | Untested |
| 16 | `NOT-TOKEN-0016` | GET /api/notifications/push-config — Firebase:Web:VapidKey chỉ chứa khoảng trắng [NOT-TOKEN-0016] | Minor | Untested |
| 17 | `NOT-TOKEN-0017` | GET /api/notifications/push-config — Bỏ trống trường tùy chọn AuthDomain nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0017] | Major | Untested |
| 18 | `NOT-TOKEN-0018` | GET /api/notifications/push-config — Bỏ trống trường tùy chọn StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0018] | Major | Untested |
| 19 | `NOT-TOKEN-0019` | GET /api/notifications/push-config — Bỏ trống cả AuthDomain và StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0019] | Major | Untested |
| 20 | `NOT-TOKEN-0020` | GET /api/notifications/push-config — DI không đăng ký IFirebasePushDispatcher (pushDispatcher = null) [NOT-TOKEN-0020] | Major | Untested |
| 21 | `NOT-TOKEN-0021` | GET /api/notifications/push-config — Bảo mật: không rò rỉ Firebase:CredentialsJson vào JSON trả về [NOT-TOKEN-0021] | Critical | Untested |
| 22 | `NOT-TOKEN-0022` | GET /api/notifications/push-config — Bảo mật: không rò rỉ đường dẫn file nội bộ Firebase:CredentialsPath [NOT-TOKEN-0022] | Critical | Untested |
| 23 | `NOT-TOKEN-0023` | GET /api/notifications/push-config — Bảo mật: không lộ Firebase:Web:LinkBaseUrl hoặc Smtp:Password trong push-config [NOT-TOKEN-0023] | Critical | Untested |
| 24 | `NOT-TOKEN-0024` | GET /api/notifications/push-config — Web Push cấu hình đủ nhưng Server Admin SDK chưa có credential (transport.IsAvailable=false) [NOT-TOKEN-0024] | Major | Untested |
| 25 | `NOT-TOKEN-0025` | GET /api/notifications/push-config — Server Admin SDK đã cấu hình nhưng Web Push thiếu VapidKey [NOT-TOKEN-0025] | Major | Untested |
| 26 | `NOT-TOKEN-0026` | GET /api/notifications/push-config — Tính bất biến: gọi GET /push-config không ghi bất kỳ dòng nào vào DB [NOT-TOKEN-0026] | Minor | Untested |
| 27 | `NOT-TOKEN-0027` | GET /api/notifications/push-config — Sai HTTP method: POST /api/notifications/push-config [NOT-TOKEN-0027] | Minor | Untested |
| 28 | `NOT-TOKEN-0028` | GET /api/notifications/push-config — Sai HTTP method: DELETE /api/notifications/push-config [NOT-TOKEN-0028] | Minor | Untested |
| 29 | `NOT-TOKEN-0029` | GET /api/notifications/push-config — Kiểm tra kiểu dữ liệu JSON camelCase của ApiResponse<FirebaseWebPushConfigDto> [NOT-TOKEN-0029] | Minor | Untested |
| 30 | `NOT-TOKEN-0030` | GET /api/notifications/push-config — Gửi kèm query tham số lạ ?debug=true&includeSecrets=1 không làm lộ thêm dữ liệu [NOT-TOKEN-0030] | Major | Untested |
| 31 | `NOT-TOKEN-0031` | POST /api/notifications/device-tokens — Xác thực & Role: Không có header Authorization [NOT-TOKEN-0031] | Critical | Untested |
| 32 | `NOT-TOKEN-0032` | POST /api/notifications/device-tokens — Xác thực & Role: JWT hết hạn [NOT-TOKEN-0032] | Critical | Untested |
| 33 | `NOT-TOKEN-0033` | POST /api/notifications/device-tokens — Xác thực & Role: JWT sai chữ ký [NOT-TOKEN-0033] | Critical | Untested |
| 34 | `NOT-TOKEN-0034` | POST /api/notifications/device-tokens — Xác thực & Role: JWT hợp lệ nhưng thiếu claim NameIdentifier/sub [NOT-TOKEN-0034] | Critical | Untested |
| 35 | `NOT-TOKEN-0035` | POST /api/notifications/device-tokens — Xác thực & Role: JWT có sub không phải số nguyên (`sub='guest'`) [NOT-TOKEN-0035] | Major | Untested |
| 36 | `NOT-TOKEN-0036` | POST /api/notifications/device-tokens — Xác thực & Role: Member còn hạn đăng ký token hợp lệ [NOT-TOKEN-0036] | Critical | Untested |
| 37 | `NOT-TOKEN-0037` | POST /api/notifications/device-tokens — Xác thực & Role: Member đã hết hạn VIP vẫn đăng ký được token để nhận nhắc gia hạn [NOT-TOKEN-0037] | Major | Untested |
| 38 | `NOT-TOKEN-0038` | POST /api/notifications/device-tokens — Xác thực & Role: Chef đăng ký device token [NOT-TOKEN-0038] | Major | Untested |
| 39 | `NOT-TOKEN-0039` | POST /api/notifications/device-tokens — Xác thực & Role: Admin đăng ký device token [NOT-TOKEN-0039] | Major | Untested |
| 40 | `NOT-TOKEN-0040` | POST /api/notifications/device-tokens — Xác thực & Role: Tài khoản FREE đăng ký device token (nhận broadcast ALL) [NOT-TOKEN-0040] | Major | Untested |
| 41 | `NOT-TOKEN-0041` | POST /api/notifications/device-tokens — Biên Token: Token rỗng `""` [NOT-TOKEN-0041] | Major | Untested |
| 42 | `NOT-TOKEN-0042` | POST /api/notifications/device-tokens — Biên Token: Token chỉ gồm khoảng trắng `"   "` [NOT-TOKEN-0042] | Major | Untested |
| 43 | `NOT-TOKEN-0043` | POST /api/notifications/device-tokens — Biên Token: Token gồm tab và xuống dòng `"\t\r\n"` [NOT-TOKEN-0043] | Minor | Untested |
| 44 | `NOT-TOKEN-0044` | POST /api/notifications/device-tokens — Biên Token: Token = null trong JSON [NOT-TOKEN-0044] | Major | Untested |
| 45 | `NOT-TOKEN-0045` | POST /api/notifications/device-tokens — Biên Token: Bỏ thuộc tính `token` khỏi JSON (`{"platform":"WEB"}`) [NOT-TOKEN-0045] | Major | Untested |
| 46 | `NOT-TOKEN-0046` | POST /api/notifications/device-tokens — Biên Token: Biên dưới hợp lệ: Token dài đúng 1 ký tự `"a"` [NOT-TOKEN-0046] | Major | Untested |
| 47 | `NOT-TOKEN-0047` | POST /api/notifications/device-tokens — Biên Token: Token dài 2 ký tự `"ab"` [NOT-TOKEN-0047] | Minor | Untested |
| 48 | `NOT-TOKEN-0048` | POST /api/notifications/device-tokens — Biên Token: Token định dạng thực tế FCM (163 ký tự chứa dấu hai chấm, gạch ngang, gạch dưới) [NOT-TOKEN-0048] | Critical | Untested |
| 49 | `NOT-TOKEN-0049` | POST /api/notifications/device-tokens — Biên Token: Token có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-TOKEN-0049] | Major | Untested |
| 50 | `NOT-TOKEN-0050` | POST /api/notifications/device-tokens — Biên Token: Biên trên hợp lệ: Token dài đúng 512 ký tự [NOT-TOKEN-0050] | Major | Untested |
| 51 | `NOT-TOKEN-0051` | POST /api/notifications/device-tokens — Biên Token: Biên 512 ký tự kèm khoảng trắng bao ngoài (516 ký tự thô -> Trim còn 512) [NOT-TOKEN-0051] | Major | Untested |
| 52 | `NOT-TOKEN-0052` | POST /api/notifications/device-tokens — Biên Token: Vượt biên trên: Token dài 513 ký tự [NOT-TOKEN-0052] | Major | Untested |
| 53 | `NOT-TOKEN-0053` | POST /api/notifications/device-tokens — Biên Token: Token quá dài 1024 ký tự [NOT-TOKEN-0053] | Major | Untested |
| 54 | `NOT-TOKEN-0054` | POST /api/notifications/device-tokens — Biên Token: Token chứa ký tự Unicode trong phạm vi 512 ký tự [NOT-TOKEN-0054] | Minor | Untested |
| 55 | `NOT-TOKEN-0055` | POST /api/notifications/device-tokens — Biên Token: Payload JSON sai cú pháp (`{"token":`) [NOT-TOKEN-0055] | Major | Untested |
| 56 | `NOT-TOKEN-0056` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"WEB"` [NOT-TOKEN-0056] | Critical | Untested |
| 57 | `NOT-TOKEN-0057` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"ANDROID"` [NOT-TOKEN-0057] | Critical | Untested |
| 58 | `NOT-TOKEN-0058` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"web"` -> chuẩn hóa thành `"WEB"` [NOT-TOKEN-0058] | Major | Untested |
| 59 | `NOT-TOKEN-0059` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"android"` -> chuẩn hóa thành `"ANDROID"` [NOT-TOKEN-0059] | Major | Untested |
| 60 | `NOT-TOKEN-0060` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"WeB"` [NOT-TOKEN-0060] | Minor | Untested |
| 61 | `NOT-TOKEN-0061` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"AnDrOiD"` [NOT-TOKEN-0061] | Minor | Untested |
| 62 | `NOT-TOKEN-0062` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  web  "` [NOT-TOKEN-0062] | Major | Untested |
| 63 | `NOT-TOKEN-0063` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  android  "` [NOT-TOKEN-0063] | Major | Untested |
| 64 | `NOT-TOKEN-0064` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Bỏ thuộc tính `platform` khỏi JSON -> nhận mặc định DTO `"WEB"` [NOT-TOKEN-0064] | Major | Untested |
| 65 | `NOT-TOKEN-0065` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": null` -> toán tử `?? "WEB"` gán mặc định `"WEB"` [NOT-TOKEN-0065] | Major | Untested |
| 66 | `NOT-TOKEN-0066` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": ""` (chuỗi rỗng khác null!) -> bị từ chối 400 [NOT-TOKEN-0066] | Major | Untested |
| 67 | `NOT-TOKEN-0067` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": "   "` (chỉ khoảng trắng) -> bị từ chối 400 [NOT-TOKEN-0067] | Major | Untested |
| 68 | `NOT-TOKEN-0068` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"IOS"` [NOT-TOKEN-0068] | Major | Untested |
| 69 | `NOT-TOKEN-0069` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"ios"` chữ thường [NOT-TOKEN-0069] | Minor | Untested |
| 70 | `NOT-TOKEN-0070` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"DESKTOP"` [NOT-TOKEN-0070] | Minor | Untested |
| 71 | `NOT-TOKEN-0071` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"WINDOWS"` [NOT-TOKEN-0071] | Minor | Untested |
| 72 | `NOT-TOKEN-0072` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"MACOS"` [NOT-TOKEN-0072] | Minor | Untested |
| 73 | `NOT-TOKEN-0073` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"CHROME"` [NOT-TOKEN-0073] | Minor | Untested |
| 74 | `NOT-TOKEN-0074` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"HUAWEI"` [NOT-TOKEN-0074] | Minor | Untested |
| 75 | `NOT-TOKEN-0075` | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chứa chuỗi SQL/XSS sentinel `"WEB'; DROP TABLE--"` [NOT-TOKEN-0075] | Critical | Untested |
| 76 | `NOT-TOKEN-0076` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký mới lần đầu tạo đúng CreatedAtUtc == UpdatedAtUtc [NOT-TOKEN-0076] | Critical | Untested |
| 77 | `NOT-TOKEN-0077` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token cho cùng User 2001 giữ nguyên CreatedAtUtc và chỉ nâng UpdatedAtUtc [NOT-TOKEN-0077] | Major | Untested |
| 78 | `NOT-TOKEN-0078` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token kèm khoảng trắng biên vẫn khớp bản ghi cũ (không tạo bản ghi thứ hai) [NOT-TOKEN-0078] | Major | Untested |
| 79 | `NOT-TOKEN-0079` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Cùng User 2001 cập nhật Platform từ WEB sang ANDROID trên token đã tồn tại [NOT-TOKEN-0079] | Major | Untested |
| 80 | `NOT-TOKEN-0080` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu (Ownership Transfer): User 2002 đăng nhập trên trình duyệt cũ của User 2001 [NOT-TOKEN-0080] | Critical | Untested |
| 81 | `NOT-TOKEN-0081` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu từ Member sang Admin trên cùng thiết bị rồi kiểm tra push-status [NOT-TOKEN-0081] | Major | Untested |
| 82 | `NOT-TOKEN-0082` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu qua lại A -> B -> A vẫn duy trì đúng 1 bản ghi duy nhất [NOT-TOKEN-0082] | Major | Untested |
| 83 | `NOT-TOKEN-0083` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký đồng thời 2 thiết bị khác nhau (1 Laptop WEB + 1 Điện thoại ANDROID) [NOT-TOKEN-0083] | Critical | Untested |
| 84 | `NOT-TOKEN-0084` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký 5 trình duyệt WEB khác nhau [NOT-TOKEN-0084] | Major | Untested |
| 85 | `NOT-TOKEN-0085` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Hai User khác nhau đăng ký hai token khác nhau cùng lúc [NOT-TOKEN-0085] | Major | Untested |
| 86 | `NOT-TOKEN-0086` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Phân biệt chữ hoa/thường trên chuỗi FCM token (token có case khác nhau là 2 token riêng) [NOT-TOKEN-0086] | Critical | Untested |
| 87 | `NOT-TOKEN-0087` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Bỏ qua trường thừa `userId` trong JSON body để chống gán trộm token cho tài khoản khác [NOT-TOKEN-0087] | Critical | Untested |
| 88 | `NOT-TOKEN-0088` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Kiểm tra thông điệp phản hồi chuẩn khi đăng ký thành công [NOT-TOKEN-0088] | Minor | Untested |
| 89 | `NOT-TOKEN-0089` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Sai HTTP method: PUT /api/notifications/device-tokens [NOT-TOKEN-0089] | Minor | Untested |
| 90 | `NOT-TOKEN-0090` | POST /api/notifications/device-tokens — Upsert & Sở hữu: Token đăng ký của User chưa từng có trong bảng NotificationRecipients sẽ được tính vào broadcast ALL [NOT-TOKEN-0090] | Critical | Untested |
| 91 | `NOT-TOKEN-0091` | DELETE /api/notifications/device-tokens — Xác thực: Không gửi Authorization header [NOT-TOKEN-0091] | Critical | Untested |
| 92 | `NOT-TOKEN-0092` | DELETE /api/notifications/device-tokens — Xác thực: JWT đã hết hạn [NOT-TOKEN-0092] | Critical | Untested |
| 93 | `NOT-TOKEN-0093` | DELETE /api/notifications/device-tokens — Xác thực: JWT sai chữ ký [NOT-TOKEN-0093] | Critical | Untested |
| 94 | `NOT-TOKEN-0094` | DELETE /api/notifications/device-tokens — Xác thực: JWT thiếu claim NameIdentifier/sub [NOT-TOKEN-0094] | Critical | Untested |
| 95 | `NOT-TOKEN-0095` | DELETE /api/notifications/device-tokens — Xác thực: JWT có sub không parse được sang int (`sub='nan'`) [NOT-TOKEN-0095] | Major | Untested |
| 96 | `NOT-TOKEN-0096` | DELETE /api/notifications/device-tokens — Hủy đăng ký qua query string chuẩn `?token=tok-web-1` (kiểu Axios/Retrofit) [NOT-TOKEN-0096] | Critical | Untested |
| 97 | `NOT-TOKEN-0097` | DELETE /api/notifications/device-tokens — Hủy đăng ký token ANDROID qua query string [NOT-TOKEN-0097] | Major | Untested |
| 98 | `NOT-TOKEN-0098` | DELETE /api/notifications/device-tokens — Query string có khoảng trắng bao ngoài `?token=%20%20tok-web-1%20%20` [NOT-TOKEN-0098] | Major | Untested |
| 99 | `NOT-TOKEN-0099` | DELETE /api/notifications/device-tokens — Query string chứa ký tự đặc biệt FCM (`:`, `-`, `_`) đã URL-encode [NOT-TOKEN-0099] | Major | Untested |
| 100 | `NOT-TOKEN-0100` | DELETE /api/notifications/device-tokens — Query string rỗng `?token=` và không có JSON body [NOT-TOKEN-0100] | Major | Untested |
| 101 | `NOT-TOKEN-0101` | DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20%20%20` và không có body [NOT-TOKEN-0101] | Major | Untested |
| 102 | `NOT-TOKEN-0102` | DELETE /api/notifications/device-tokens — Không gửi cả query string lẫn body [NOT-TOKEN-0102] | Major | Untested |
| 103 | `NOT-TOKEN-0103` | DELETE /api/notifications/device-tokens — Member đã hết hạn VIP vẫn hủy được device token khi logout [NOT-TOKEN-0103] | Major | Untested |
| 104 | `NOT-TOKEN-0104` | DELETE /api/notifications/device-tokens — Admin hủy device token của chính mình qua query [NOT-TOKEN-0104] | Minor | Untested |
| 105 | `NOT-TOKEN-0105` | DELETE /api/notifications/device-tokens — Chef hủy device token của chính mình qua query [NOT-TOKEN-0105] | Minor | Untested |
| 106 | `NOT-TOKEN-0106` | DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body `{"token":"tok-web-1"}` với `Content-Type: application/json` [NOT-TOKEN-0106] | Critical | Untested |
| 107 | `NOT-TOKEN-0107` | DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body với `Content-Type: application/json; charset=utf-8` [NOT-TOKEN-0107] | Major | Untested |
| 108 | `NOT-TOKEN-0108` | DELETE /api/notifications/device-tokens — JSON body có khoảng trắng quanh token `{"token":"  tok-web-1  "}` [NOT-TOKEN-0108] | Major | Untested |
| 109 | `NOT-TOKEN-0109` | DELETE /api/notifications/device-tokens — Query string rỗng `?token=` nhưng có JSON body hợp lệ -> fallback sang JSON body thành công [NOT-TOKEN-0109] | Major | Untested |
| 110 | `NOT-TOKEN-0110` | DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20` nhưng có JSON body hợp lệ -> fallback sang JSON body [NOT-TOKEN-0110] | Minor | Untested |
| 111 | `NOT-TOKEN-0111` | DELETE /api/notifications/device-tokens — Gửi đồng thời cả query `?token=tok-web-1` và JSON body `{"token":"tok-and-1"}` -> ưu tiên query string [NOT-TOKEN-0111] | Critical | Untested |
| 112 | `NOT-TOKEN-0112` | DELETE /api/notifications/device-tokens — Query hợp lệ kèm JSON body sai cú pháp -> vẫn thành công vì không cần parse body [NOT-TOKEN-0112] | Major | Untested |
| 113 | `NOT-TOKEN-0113` | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` nhưng JSON sai cú pháp `{"token":` [NOT-TOKEN-0113] | Critical | Untested |
| 114 | `NOT-TOKEN-0114` | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body rỗng 0 byte [NOT-TOKEN-0114] | Major | Untested |
| 115 | `NOT-TOKEN-0115` | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body `null` [NOT-TOKEN-0115] | Major | Untested |
| 116 | `NOT-TOKEN-0116` | DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":""}` [NOT-TOKEN-0116] | Major | Untested |
| 117 | `NOT-TOKEN-0117` | DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":"   "}` [NOT-TOKEN-0117] | Minor | Untested |
| 118 | `NOT-TOKEN-0118` | DELETE /api/notifications/device-tokens — Không có query, JSON body `{}` thiếu thuộc tính token [NOT-TOKEN-0118] | Major | Untested |
| 119 | `NOT-TOKEN-0119` | DELETE /api/notifications/device-tokens — Không có query, gửi body JSON nhưng `Content-Type: text/plain` (không phải JSON) [NOT-TOKEN-0119] | Major | Untested |
| 120 | `NOT-TOKEN-0120` | DELETE /api/notifications/device-tokens — Không có query, JSON body là mảng `[1,2,3]` sai kiểu object [NOT-TOKEN-0120] | Major | Untested |
| 121 | `NOT-TOKEN-0121` | DELETE /api/notifications/device-tokens — Cô lập thiết bị cùng User: xóa `tok-web-1` không làm mất `tok-and-1` của cùng User 2001 [NOT-TOKEN-0121] | Critical | Untested |
| 122 | `NOT-TOKEN-0122` | DELETE /api/notifications/device-tokens — Bảo vệ quyền sở hữu: User 2001 cố xóa token `tok-u2002` đang thuộc User 2002 [NOT-TOKEN-0122] | Critical | Untested |
| 123 | `NOT-TOKEN-0123` | DELETE /api/notifications/device-tokens — Bảo vệ sau chuyển quyền sở hữu: User cũ 2001 gọi logout xóa token đã chuyển sang User 2002 [NOT-TOKEN-0123] | Critical | Untested |
| 124 | `NOT-TOKEN-0124` | DELETE /api/notifications/device-tokens — Admin 9001 gọi DELETE device-tokens với token của Member 2001 cũng không xóa nhầm [NOT-TOKEN-0124] | Major | Untested |
| 125 | `NOT-TOKEN-0125` | DELETE /api/notifications/device-tokens — Chef 2004 cố xóa token của Member 2001 [NOT-TOKEN-0125] | Major | Untested |
| 126 | `NOT-TOKEN-0126` | DELETE /api/notifications/device-tokens — Hủy token không tồn tại trong DB (lũy đẳng khi logout nhiều lần) [NOT-TOKEN-0126] | Major | Untested |
| 127 | `NOT-TOKEN-0127` | DELETE /api/notifications/device-tokens — Gọi DELETE cùng một token 2 lần liên tiếp [NOT-TOKEN-0127] | Major | Untested |
| 128 | `NOT-TOKEN-0128` | DELETE /api/notifications/device-tokens — Hai request DELETE cùng một token gửi song song khi người dùng bấm Logout đúp [NOT-TOKEN-0128] | Major | Untested |
| 129 | `NOT-TOKEN-0129` | DELETE /api/notifications/device-tokens — Đăng ký lại ngay cùng một token vừa mới DELETE [NOT-TOKEN-0129] | Major | Untested |
| 130 | `NOT-TOKEN-0130` | DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 WebDeviceCount sau khi DELETE token WEB [NOT-TOKEN-0130] | Major | Untested |
| 131 | `NOT-TOKEN-0131` | DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 AndroidDeviceCount sau khi DELETE token ANDROID [NOT-TOKEN-0131] | Major | Untested |
| 132 | `NOT-TOKEN-0132` | DELETE /api/notifications/device-tokens — User chỉ có mặt nhờ DeviceTokens (không có trong Recipients): sau khi DELETE hết token thì không còn nằm trong broadcast ALL [NOT-TOKEN-0132] | Major | Untested |
| 133 | `NOT-TOKEN-0133` | DELETE /api/notifications/device-tokens — Phân biệt hoa/thường khi xóa: gửi `?token=TOK-WEB-1` (in hoa) không xóa nhầm `tok-web-1` (in thường) trên store phân biệt case [NOT-TOKEN-0133] | Minor | Untested |
| 134 | `NOT-TOKEN-0134` | DELETE /api/notifications/device-tokens — JSON body gửi kèm trường giả `{"token":"tok-u2002","userId":2002}` từ tài khoản 2001 [NOT-TOKEN-0134] | Critical | Untested |
| 135 | `NOT-TOKEN-0135` | DELETE /api/notifications/device-tokens — Token dài đúng 512 ký tự vẫn xóa được bình thường qua JSON body [NOT-TOKEN-0135] | Minor | Untested |
| 136 | `NOT-TOKEN-0136` | DELETE /api/notifications/device-tokens — Token dài >512 ký tự gửi vào DELETE không gây lỗi SQL [NOT-TOKEN-0136] | Minor | Untested |
| 137 | `NOT-TOKEN-0137` | DELETE /api/notifications/device-tokens — Chuỗi SQL injection sentinel trong `?token=' OR 1=1--` [NOT-TOKEN-0137] | Critical | Untested |
| 138 | `NOT-TOKEN-0138` | DELETE /api/notifications/device-tokens — Kiểm tra thông điệp JSON chuẩn khi xóa thành công [NOT-TOKEN-0138] | Minor | Untested |
| 139 | `NOT-TOKEN-0139` | PATCH /api/notifications/device-tokens — Sai HTTP method: PATCH /api/notifications/device-tokens [NOT-TOKEN-0139] | Minor | Untested |
| 140 | `NOT-TOKEN-0140` | DELETE /api/notifications/device-tokens — Xóa token không làm ảnh hưởng đến lịch sử bảng Notifications của User 2001 [NOT-TOKEN-0140] | Major | Untested |
| 141 | `NOT-TOKEN-0141` | FCM Push Dispatcher & Transport — BuildMessages gán đúng Token đăng ký và để Fid = null [NOT-TOKEN-0141] | Critical | Untested |
| 142 | `NOT-TOKEN-0142` | FCM Push Dispatcher & Transport — BuildMessages điền đủ 5 khóa chuẩn trong từ điển Data [NOT-TOKEN-0142] | Major | Untested |
| 143 | `NOT-TOKEN-0143` | FCM Push Dispatcher & Transport — BuildMessages chuẩn hóa CreatedAt kiểu Unspecified sang UTC ISO-8601 ('O') [NOT-TOKEN-0143] | Major | Untested |
| 144 | `NOT-TOKEN-0144` | FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl = null về '/' trong Data['targetUrl'] [NOT-TOKEN-0144] | Major | Untested |
| 145 | `NOT-TOKEN-0145` | FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl chỉ có khoảng trắng về '/' [NOT-TOKEN-0145] | Minor | Untested |
| 146 | `NOT-TOKEN-0146` | FCM Push Dispatcher & Transport — BuildMessages cấu hình Android Priority = High và ChannelId chuẩn [NOT-TOKEN-0146] | Major | Untested |
| 147 | `NOT-TOKEN-0147` | FCM Push Dispatcher & Transport — BuildMessages đồng bộ Title và Body trên cả Notification gốc và Android.Notification [NOT-TOKEN-0147] | Minor | Untested |
| 148 | `NOT-TOKEN-0148` | FCM Push Dispatcher & Transport — BuildMessages đặt header Webpush Urgency = high [NOT-TOKEN-0148] | Minor | Untested |
| 149 | `NOT-TOKEN-0149` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTPS -> sinh FcmOptions.Link HTTPS đầy đủ [NOT-TOKEN-0149] | Critical | Untested |
| 150 | `NOT-TOKEN-0150` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTP localhost -> để FcmOptions = null tránh lỗi SDK [NOT-TOKEN-0150] | Critical | Untested |
| 151 | `NOT-TOKEN-0151` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + không cấu hình LinkBaseUrl (null) -> FcmOptions = null [NOT-TOKEN-0151] | Major | Untested |
| 152 | `NOT-TOKEN-0152` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl đã là URL tuyệt đối HTTPS -> dùng trực tiếp bất kể LinkBaseUrl [NOT-TOKEN-0152] | Major | Untested |
| 153 | `NOT-TOKEN-0153` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl là URL tuyệt đối HTTP không mã hóa -> FcmOptions = null [NOT-TOKEN-0153] | Major | Untested |
| 154 | `NOT-TOKEN-0154` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng protocol-relative `//evil.example.test` -> FcmOptions = null [NOT-TOKEN-0154] | Critical | Untested |
| 155 | `NOT-TOKEN-0155` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng scheme nguy hiểm `javascript:alert(1)` -> FcmOptions = null [NOT-TOKEN-0155] | Critical | Untested |
| 156 | `NOT-TOKEN-0156` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl thiếu dấu `/` đầu (`recipes/42`) -> FcmOptions = null [NOT-TOKEN-0156] | Minor | Untested |
| 157 | `NOT-TOKEN-0157` | FCM Push Dispatcher & Transport — BuildMessages với danh sách rỗng 0 token -> trả danh sách rỗng [NOT-TOKEN-0157] | Minor | Untested |
| 158 | `NOT-TOKEN-0158` | FCM Push Dispatcher & Transport — BuildMessages với 3 token tạo đúng 3 đối tượng Message theo đúng thứ tự token [NOT-TOKEN-0158] | Minor | Untested |
| 159 | `NOT-TOKEN-0159` | FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport chưa cấu hình CredentialsJson/CredentialsPath -> IsAvailable = false [NOT-TOKEN-0159] | Major | Untested |
| 160 | `NOT-TOKEN-0160` | FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport trỏ tới đường dẫn CredentialsPath không tồn tại -> IsAvailable = false an toàn [NOT-TOKEN-0160] | Major | Untested |
| 161 | `NOT-TOKEN-0161` | FCM Push Dispatcher & Transport — DispatchAsync khi danh sách notifications rỗng -> thoát sớm 0 truy vấn DB, 0 lượt gọi transport [NOT-TOKEN-0161] | Minor | Untested |
| 162 | `NOT-TOKEN-0162` | FCM Push Dispatcher & Transport — DispatchAsync khi transport.IsAvailable = false -> thoát sớm không chạm DB hay mạng [NOT-TOKEN-0162] | Major | Untested |
| 163 | `NOT-TOKEN-0163` | FCM Push Dispatcher & Transport — DispatchAsync khi người nhận chưa đăng ký device token nào -> 0 lượt gọi transport [NOT-TOKEN-0163] | Critical | Untested |
| 164 | `NOT-TOKEN-0164` | FCM Push Dispatcher & Transport — DispatchAsync gửi đúng cho 1 token đã đăng ký của User 7 [NOT-TOKEN-0164] | Critical | Untested |
| 165 | `NOT-TOKEN-0165` | FCM Push Dispatcher & Transport — DispatchAsync gửi cho User 7 có cả token WEB lẫn ANDROID trong cùng 1 batch [NOT-TOKEN-0165] | Major | Untested |
| 166 | `NOT-TOKEN-0166` | FCM Push Dispatcher & Transport — DispatchAsync đúng biên batch tối đa 500 token -> chỉ chia thành 1 batch duy nhất [NOT-TOKEN-0166] | Major | Untested |
| 167 | `NOT-TOKEN-0167` | FCM Push Dispatcher & Transport — DispatchAsync vượt biên 501 token -> tách chính xác thành 2 batch (500 + 1) [NOT-TOKEN-0167] | Critical | Untested |
| 168 | `NOT-TOKEN-0168` | FCM Push Dispatcher & Transport — DispatchAsync với 505 token -> tách thành 2 batch (500 + 5) [NOT-TOKEN-0168] | Major | Untested |
| 169 | `NOT-TOKEN-0169` | FCM Push Dispatcher & Transport — DispatchAsync với 1000 token -> tách thành đúng 2 batch (500 + 500) [NOT-TOKEN-0169] | Major | Untested |
| 170 | `NOT-TOKEN-0170` | FCM Push Dispatcher & Transport — DispatchAsync với 1005 token -> tách thành 3 batch (500 + 500 + 5) [NOT-TOKEN-0170] | Major | Untested |
| 171 | `NOT-TOKEN-0171` | FCM Push Dispatcher & Transport — DispatchAsync cho đợt broadcast 3 User (User 1 có 2 token, User 2 có 0 token, User 3 có 1 token) [NOT-TOKEN-0171] | Major | Untested |
| 172 | `NOT-TOKEN-0172` | FCM Push Dispatcher & Transport — Tự động xóa (prune) token bị FCM báo lỗi Unregistered khỏi DB [NOT-TOKEN-0172] | Critical | Untested |
| 173 | `NOT-TOKEN-0173` | FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi InvalidArgument [NOT-TOKEN-0173] | Major | Untested |
| 174 | `NOT-TOKEN-0174` | FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi SenderIdMismatch [NOT-TOKEN-0174] | Major | Untested |
| 175 | `NOT-TOKEN-0175` | FCM Push Dispatcher & Transport — KHÔNG xóa token khi FCM gặp lỗi tạm thời (Unavailable / Internal / QuotaExceeded) [NOT-TOKEN-0175] | Critical | Untested |
| 176 | `NOT-TOKEN-0176` | FCM Push Dispatcher & Transport — Dọn sạch token hỏng nằm rải rác ở cả batch 1 (500) và batch 2 (5) [NOT-TOKEN-0176] | Major | Untested |
| 177 | `NOT-TOKEN-0177` | FCM Push Dispatcher & Transport — Dedupe tập invalidTokens khi cùng một user nhận 2 thông báo liên tiếp trong 1 đợt trước khi xóa [NOT-TOKEN-0177] | Major | Untested |
| 178 | `NOT-TOKEN-0178` | FCM Push Dispatcher & Transport — Chịu lỗi: transport ném ngoại lệ HttpRequestException ở batch 1 không làm mất thông báo in-app và vẫn chạy tiếp batch 2 [NOT-TOKEN-0178] | Critical | Untested |
| 179 | `NOT-TOKEN-0179` | FCM Push Dispatcher & Transport — Tôn trọng hủy tác vụ: OperationCanceledException từ CancellationToken không bị nuốt [NOT-TOKEN-0179] | Major | Untested |
| 180 | `NOT-TOKEN-0180` | FCM Push Dispatcher & Transport — PersistAndPushAsync đảm bảo thứ tự: Lưu SQL trước -> bắn SignalR -> bắn Firebase FCM [NOT-TOKEN-0180] | Critical | Untested |
| 181 | `NOT-TOKEN-0181` | FCM Push Dispatcher & Transport — InitializeMessaging: CredentialsJson sai cấu trúc JSON hoặc thiếu trường ServiceAccount -> catch lỗi và hạ IsAvailable = false an toàn [NOT-TOKEN-0181] | Critical | Untested |
| 182 | `NOT-TOKEN-0182` | FCM Push Dispatcher & Transport — InitializeMessaging: cả CredentialsJson và CredentialsPath đều là khoảng trắng -> ghi LogInformation và tắt push [NOT-TOKEN-0182] | Major | Untested |
| 183 | `NOT-TOKEN-0183` | FCM Push Dispatcher & Transport — InitializeMessaging: ưu tiên đọc CredentialsJson khi cả CredentialsJson và CredentialsPath cùng được khai báo [NOT-TOKEN-0183] | Major | Untested |
| 184 | `NOT-TOKEN-0184` | FCM Push Dispatcher & Transport — InitializeMessaging: tái sử dụng instance `FirebaseApp.GetInstance('JamesThewNotificationFcm')` đã khởi tạo sẵn [NOT-TOKEN-0184] | Major | Untested |
| 185 | `NOT-TOKEN-0185` | FCM Push Dispatcher & Transport — InitializeMessaging: cơ chế `Lazy<FirebaseMessaging?>` chỉ khởi tạo SDK đúng 1 lần khi kiểm tra `IsAvailable` hoặc gửi tin lần đầu [NOT-TOKEN-0185] | Major | Untested |
| 186 | `NOT-TOKEN-0186` | FCM Push Dispatcher & Transport — FirebasePushDispatcher.IsConfigured phản chiếu trực tiếp `transport.IsAvailable` [NOT-TOKEN-0186] | Minor | Untested |
| 187 | `NOT-TOKEN-0187` | FCM Push Dispatcher & Transport — DispatchAsync khử trùng token (`.Distinct()`) trên cùng một UserId trước khi chia lô gửi [NOT-TOKEN-0187] | Major | Untested |
| 188 | `NOT-TOKEN-0188` | FCM Push Dispatcher & Transport — DispatchAsync so khớp chuỗi invalidTokens phân biệt chữ hoa/thường (`StringComparer.Ordinal`) [NOT-TOKEN-0188] | Major | Untested |
| 189 | `NOT-TOKEN-0189` | FCM Push Dispatcher & Transport — RemoveInvalidTokensAsync khi token hỏng vừa bị người dùng chủ động Logout xóa trước đó (`staleRecords.Count == 0`) [NOT-TOKEN-0189] | Major | Untested |
| 190 | `NOT-TOKEN-0190` | FCM Push Dispatcher & Transport — DispatchAsync dọn token hỏng đồng thời của nhiều User khác nhau trong cùng một đợt broadcast [NOT-TOKEN-0190] | Critical | Untested |
| 191 | `NOT-TOKEN-0191` | FCM Push Dispatcher & Transport — DispatchAsync dùng `IServiceScopeFactory.CreateAsyncScope()` riêng để không xung đột với `NotificationDbContext` của caller [NOT-TOKEN-0191] | Major | Untested |
| 192 | `NOT-TOKEN-0192` | FCM Push Dispatcher & Transport — SendMulticastAsync trên transport thật trả kết quả rỗng `(0, 0)` ngay khi danh sách `tokens` truyền vào có `Count == 0` [NOT-TOKEN-0192] | Minor | Untested |
| 193 | `NOT-TOKEN-0193` | FCM Push Dispatcher & Transport — PersistAndPushAsync với danh sách rỗng `[]` thoát ngay ở dòng đầu không gọi `SaveChangesAsync`, SignalR hay FCM [NOT-TOKEN-0193] | Minor | Untested |
| 194 | `NOT-TOKEN-0194` | FCM Push Dispatcher & Transport — PersistAndPushAsync khi `pushDispatcher == null` vẫn lưu SQL và bắn SignalR cho tất cả người nhận bình thường [NOT-TOKEN-0194] | Major | Untested |
| 195 | `NOT-TOKEN-0195` | FCM Push Dispatcher & Transport — BuildMessages giữ nguyên ký tự tiếng Việt Unicode và emoji trong cả Notification.Title/Body lẫn từ điển Data [NOT-TOKEN-0195] | Major | Untested |
| 196 | `NOT-TOKEN-0196` | FCM Push Dispatcher & Transport — BuildMessages với `NotificationId = 0` (chưa lưu) và `NotificationId = 12345` (đã lưu) chuyển đổi sang chuỗi số chính xác [NOT-TOKEN-0196] | Minor | Untested |
| 197 | `NOT-TOKEN-0197` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl có dấu gạch chéo cuối `'https://jamesthew.example.com/'` ghép với `'/recipes/42'` không sinh hai dấu `//` thừa [NOT-TOKEN-0197] | Major | Untested |
| 198 | `NOT-TOKEN-0198` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl bị cấu hình sai cú pháp URL `'not a url'` -> trả null an toàn không ném UriFormatException [NOT-TOKEN-0198] | Major | Untested |
| 199 | `NOT-TOKEN-0199` | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl có query và hash fragment `'/recipes/42?lang=vi#steps'` ghép với HTTPS base URL giữ đủ query/fragment [NOT-TOKEN-0199] | Minor | Untested |
| 200 | `NOT-TOKEN-0200` | FCM Push Dispatcher & Transport — DispatchAsync với 1500 thiết bị trên 1 tài khoản thử nghiệm tải cao -> chia chính xác thành 3 batch 500 + 500 + 500 [NOT-TOKEN-0200] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-TOKEN-0001 — GET /api/notifications/push-config — Khách ẩn danh (Guest) lấy cấu hình đầy đủ 7 trường Firebase Web [NOT-TOKEN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0001 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Khách ẩn danh (Guest) lấy cấu hình đầy đủ 7 trường Firebase Web [NOT-TOKEN-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Khách ẩn danh (Guest) lấy cấu hình đầy đủ 7 trường Firebase Web. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa `Firebase:Web:*` hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Đủ 7 khóa `Firebase:Web:*` hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`[AllowAnonymous]`); `data.enabled=true` và trả đúng 7 trường public SDK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-TOKEN-0002 — GET /api/notifications/push-config — Member còn hạn lấy push-config [NOT-TOKEN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0002 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Member còn hạn lấy push-config [NOT-TOKEN-0002] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Member còn hạn lấy push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa `Firebase:Web:*`. 2) Thiết lập header xác thực cho request: Bearer JWT Member 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Member 2001; Config: Đủ 7 khóa `Firebase:Web:*`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-TOKEN-0003 — GET /api/notifications/push-config — Member hết hạn lấy push-config [NOT-TOKEN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0003 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Member hết hạn lấy push-config [NOT-TOKEN-0003] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Member hết hạn lấy push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa `Firebase:Web:*`. 2) Thiết lập header xác thực cho request: Bearer JWT Member hết hạn 2003; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Member hết hạn 2003; Config: Đủ 7 khóa `Firebase:Web:*`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-TOKEN-0004 — GET /api/notifications/push-config — Admin lấy push-config [NOT-TOKEN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0004 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Admin lấy push-config [NOT-TOKEN-0004] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Admin lấy push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa `Firebase:Web:*`. 2) Thiết lập header xác thực cho request: Bearer JWT Admin 9001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Admin 9001; Config: Đủ 7 khóa `Firebase:Web:*`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-TOKEN-0005 — GET /api/notifications/push-config — Chef lấy push-config [NOT-TOKEN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0005 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Chef lấy push-config [NOT-TOKEN-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Chef lấy push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa `Firebase:Web:*`. 2) Thiết lập header xác thực cho request: Bearer JWT Chef 2004; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Chef 2004; Config: Đủ 7 khóa `Firebase:Web:*`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-TOKEN-0006 — GET /api/notifications/push-config — Cấu hình rỗng hoàn toàn (chưa khai báo Firebase:Web) [NOT-TOKEN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0006 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Cấu hình rỗng hoàn toàn (chưa khai báo Firebase:Web) [NOT-TOKEN-0006] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Cấu hình rỗng hoàn toàn (chưa khai báo Firebase:Web). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: IConfiguration rỗng. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: IConfiguration rỗng; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`, các trường chuỗi trả `""` (không `null`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-TOKEN-0007 — GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ApiKey [NOT-TOKEN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0007 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ApiKey [NOT-TOKEN-0007] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Thiếu trường bắt buộc Firebase:Web:ApiKey. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: ApiKey='', 6 trường còn lại hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: ApiKey='', 6 trường còn lại hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-TOKEN-0008 — GET /api/notifications/push-config — Firebase:Web:ApiKey chỉ chứa khoảng trắng [NOT-TOKEN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0008 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Firebase:Web:ApiKey chỉ chứa khoảng trắng [NOT-TOKEN-0008] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Firebase:Web:ApiKey chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: ApiKey='   ', 6 trường còn lại hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: ApiKey='   ', 6 trường còn lại hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false` do `IsNullOrWhiteSpace`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-TOKEN-0009 — GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ProjectId [NOT-TOKEN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0009 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:ProjectId [NOT-TOKEN-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Thiếu trường bắt buộc Firebase:Web:ProjectId. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: ProjectId='', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: ProjectId='', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-TOKEN-0010 — GET /api/notifications/push-config — Firebase:Web:ProjectId chỉ chứa khoảng trắng [NOT-TOKEN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0010 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Firebase:Web:ProjectId chỉ chứa khoảng trắng [NOT-TOKEN-0010] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Firebase:Web:ProjectId chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: ProjectId='  ', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: ProjectId='  ', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-TOKEN-0011 — GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:MessagingSenderId [NOT-TOKEN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0011 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:MessagingSenderId [NOT-TOKEN-0011] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Thiếu trường bắt buộc Firebase:Web:MessagingSenderId. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: MessagingSenderId='', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: MessagingSenderId='', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-TOKEN-0012 — GET /api/notifications/push-config — Firebase:Web:MessagingSenderId chỉ chứa khoảng trắng [NOT-TOKEN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0012 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Firebase:Web:MessagingSenderId chỉ chứa khoảng trắng [NOT-TOKEN-0012] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Firebase:Web:MessagingSenderId chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: MessagingSenderId='\t', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: MessagingSenderId='\t', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-TOKEN-0013 — GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:AppId [NOT-TOKEN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0013 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:AppId [NOT-TOKEN-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Thiếu trường bắt buộc Firebase:Web:AppId. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: AppId='', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: AppId='', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-TOKEN-0014 — GET /api/notifications/push-config — Firebase:Web:AppId chỉ chứa khoảng trắng [NOT-TOKEN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0014 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Firebase:Web:AppId chỉ chứa khoảng trắng [NOT-TOKEN-0014] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Firebase:Web:AppId chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: AppId='   ', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: AppId='   ', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-TOKEN-0015 — GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:VapidKey [NOT-TOKEN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0015 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Thiếu trường bắt buộc Firebase:Web:VapidKey [NOT-TOKEN-0015] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Thiếu trường bắt buộc Firebase:Web:VapidKey. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: VapidKey='', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: VapidKey='', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-TOKEN-0016 — GET /api/notifications/push-config — Firebase:Web:VapidKey chỉ chứa khoảng trắng [NOT-TOKEN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0016 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Firebase:Web:VapidKey chỉ chứa khoảng trắng [NOT-TOKEN-0016] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Firebase:Web:VapidKey chỉ chứa khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: VapidKey='   ', các trường khác hợp lệ. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: VapidKey='   ', các trường khác hợp lệ; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-TOKEN-0017 — GET /api/notifications/push-config — Bỏ trống trường tùy chọn AuthDomain nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0017 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bỏ trống trường tùy chọn AuthDomain nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bỏ trống trường tùy chọn AuthDomain nhưng đủ 5 trường bắt buộc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: AuthDomain='', đủ ApiKey/ProjectId/MessagingSenderId/AppId/VapidKey. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: AuthDomain='', đủ ApiKey/ProjectId/MessagingSenderId/AppId/VapidKey; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`, `authDomain=''` (không chặn bật Web Push). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-TOKEN-0018 — GET /api/notifications/push-config — Bỏ trống trường tùy chọn StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0018 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bỏ trống trường tùy chọn StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0018] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bỏ trống trường tùy chọn StorageBucket nhưng đủ 5 trường bắt buộc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: StorageBucket='', đủ 5 trường bắt buộc. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: StorageBucket='', đủ 5 trường bắt buộc; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true`, `storageBucket=''`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-TOKEN-0019 — GET /api/notifications/push-config — Bỏ trống cả AuthDomain và StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0019 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bỏ trống cả AuthDomain và StorageBucket nhưng đủ 5 trường bắt buộc [NOT-TOKEN-0019] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bỏ trống cả AuthDomain và StorageBucket nhưng đủ 5 trường bắt buộc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Chỉ cấu hình đúng 5 trường bắt buộc. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Chỉ cấu hình đúng 5 trường bắt buộc; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=true` đúng theo điều kiện trong `GetPublicWebConfig()`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-TOKEN-0020 — GET /api/notifications/push-config — DI không đăng ký IFirebasePushDispatcher (pushDispatcher = null) [NOT-TOKEN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0020 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — DI không đăng ký IFirebasePushDispatcher (pushDispatcher = null) [NOT-TOKEN-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: DI không đăng ký IFirebasePushDispatcher (pushDispatcher = null). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Khởi tạo controller với `pushDispatcher: null`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Khởi tạo controller với `pushDispatcher: null`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; fallback an toàn về `new FirebaseWebPushConfigDto { Enabled = false }`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-TOKEN-0021 — GET /api/notifications/push-config — Bảo mật: không rò rỉ Firebase:CredentialsJson vào JSON trả về [NOT-TOKEN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0021 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bảo mật: không rò rỉ Firebase:CredentialsJson vào JSON trả về [NOT-TOKEN-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bảo mật: không rò rỉ Firebase:CredentialsJson vào JSON trả về. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Cấu hình cả `Firebase:CredentialsJson` (chứa `private_key` giả lập QA) lẫn `Firebase:Web:*`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Cấu hình cả `Firebase:CredentialsJson` (chứa `private_key` giả lập QA) lẫn `Firebase:Web:*`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON tuyệt đối không chứa `private_key`, `client_email` hay `CredentialsJson`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-TOKEN-0022 — GET /api/notifications/push-config — Bảo mật: không rò rỉ đường dẫn file nội bộ Firebase:CredentialsPath [NOT-TOKEN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0022 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bảo mật: không rò rỉ đường dẫn file nội bộ Firebase:CredentialsPath [NOT-TOKEN-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bảo mật: không rò rỉ đường dẫn file nội bộ Firebase:CredentialsPath. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Cấu hình `Firebase:CredentialsPath='/run/secrets/fcm.json'`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Cấu hình `Firebase:CredentialsPath='/run/secrets/fcm.json'`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; response chỉ có 8 thuộc tính của `FirebaseWebPushConfigDto`, không lộ đường dẫn server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-TOKEN-0023 — GET /api/notifications/push-config — Bảo mật: không lộ Firebase:Web:LinkBaseUrl hoặc Smtp:Password trong push-config [NOT-TOKEN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0023 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Bảo mật: không lộ Firebase:Web:LinkBaseUrl hoặc Smtp:Password trong push-config [NOT-TOKEN-0023] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Bảo mật: không lộ Firebase:Web:LinkBaseUrl hoặc Smtp:Password trong push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Cấu hình thêm `Firebase:Web:LinkBaseUrl` và `Smtp:Password`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Cấu hình thêm `Firebase:Web:LinkBaseUrl` và `Smtp:Password`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; không có trường cấu hình backend nào ngoài DTO cho phép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-TOKEN-0024 — GET /api/notifications/push-config — Web Push cấu hình đủ nhưng Server Admin SDK chưa có credential (transport.IsAvailable=false) [NOT-TOKEN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0024 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Web Push cấu hình đủ nhưng Server Admin SDK chưa có credential (transport.IsAvailable=false) [NOT-TOKEN-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Web Push cấu hình đủ nhưng Server Admin SDK chưa có credential (transport.IsAvailable=false). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 5 khóa `Firebase:Web:*`, không có `Firebase:CredentialsJson`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Đủ 5 khóa `Firebase:Web:*`, không có `Firebase:CredentialsJson`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `GetPublicWebConfig().Enabled` vẫn trả `true` cho trình duyệt lấy VAPID key (trạng thái server tách biệt ở `admin/push-status`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-TOKEN-0025 — GET /api/notifications/push-config — Server Admin SDK đã cấu hình nhưng Web Push thiếu VapidKey [NOT-TOKEN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0025 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Server Admin SDK đã cấu hình nhưng Web Push thiếu VapidKey [NOT-TOKEN-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Server Admin SDK đã cấu hình nhưng Web Push thiếu VapidKey. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: `transport.IsAvailable=true`, `VapidKey=''`. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: `transport.IsAvailable=true`, `VapidKey=''`; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data.enabled=false` để SPA không gọi `getToken()` lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-TOKEN-0026 — GET /api/notifications/push-config — Tính bất biến: gọi GET /push-config không ghi bất kỳ dòng nào vào DB [NOT-TOKEN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0026 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Tính bất biến: gọi GET /push-config không ghi bất kỳ dòng nào vào DB [NOT-TOKEN-0026] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Tính bất biến: gọi GET /push-config không ghi bất kỳ dòng nào vào DB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: DB rỗng; gọi `GET /api/notifications/push-config` 3 lần. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: DB rỗng; gọi `GET /api/notifications/push-config` 3 lần; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; bảng `NotificationDeviceTokens` và `Notifications` vẫn 0 bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-TOKEN-0027 — GET /api/notifications/push-config — Sai HTTP method: POST /api/notifications/push-config [NOT-TOKEN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0027 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Sai HTTP method: POST /api/notifications/push-config [NOT-TOKEN-0027] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Sai HTTP method: POST /api/notifications/push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ cấu hình. 2) Thiết lập header xác thực cho request: Bearer JWT Admin; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Admin; Config: Đủ cấu hình; Request: `POST /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-TOKEN-0028 — GET /api/notifications/push-config — Sai HTTP method: DELETE /api/notifications/push-config [NOT-TOKEN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0028 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Sai HTTP method: DELETE /api/notifications/push-config [NOT-TOKEN-0028] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Sai HTTP method: DELETE /api/notifications/push-config. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ cấu hình. 2) Thiết lập header xác thực cho request: Bearer JWT Admin; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer JWT Admin; Config: Đủ cấu hình; Request: `DELETE /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-TOKEN-0029 — GET /api/notifications/push-config — Kiểm tra kiểu dữ liệu JSON camelCase của ApiResponse<FirebaseWebPushConfigDto> [NOT-TOKEN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0029 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Kiểm tra kiểu dữ liệu JSON camelCase của ApiResponse<FirebaseWebPushConfigDto> [NOT-TOKEN-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Kiểm tra kiểu dữ liệu JSON camelCase của ApiResponse<FirebaseWebPushConfigDto>. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ 7 khóa cấu hình chuẩn. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Đủ 7 khóa cấu hình chuẩn; Request: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON có các khóa `enabled`, `apiKey`, `authDomain`, `projectId`, `storageBucket`, `messagingSenderId`, `appId`, `vapidKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-TOKEN-0030 — GET /api/notifications/push-config — Gửi kèm query tham số lạ ?debug=true&includeSecrets=1 không làm lộ thêm dữ liệu [NOT-TOKEN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0030 |
| 3 | **Tên kiểm thử** | GET /api/notifications/push-config — Gửi kèm query tham số lạ ?debug=true&includeSecrets=1 không làm lộ thêm dữ liệu [NOT-TOKEN-0030] |
| 4 | **Mô tả kiểm thử** | Xác minh endpoint công khai trả cấu hình Firebase Web SDK trong kịch bản: Gửi kèm query tham số lạ ?debug=true&includeSecrets=1 không làm lộ thêm dữ liệu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cấu hình IConfiguration: Đủ cấu hình + `CredentialsJson` test. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/push-config?debug=true&includeSecrets=1` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị `data.enabled`, danh sách khóa JSON và xác nhận không rò rỉ secret. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Config: Đủ cấu hình + `CredentialsJson` test; Request: `GET /api/notifications/push-config?debug=true&includeSecrets=1`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; query lạ bị bỏ qua hoàn toàn, chỉ trả public DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetPushConfig; FirebasePushDispatcher.GetPublicWebConfig. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-TOKEN-0031 — POST /api/notifications/device-tokens — Xác thực & Role: Không có header Authorization [NOT-TOKEN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0031 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Không có header Authorization [NOT-TOKEN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Không có header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Không gửi Authorization; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không lưu token vào DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-TOKEN-0032 — POST /api/notifications/device-tokens — Xác thực & Role: JWT hết hạn [NOT-TOKEN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0032 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: JWT hết hạn [NOT-TOKEN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT hết hạn>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT hết hạn>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; bảng `NotificationDeviceTokens` vẫn 0 dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-TOKEN-0033 — POST /api/notifications/device-tokens — Xác thực & Role: JWT sai chữ ký [NOT-TOKEN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0033 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: JWT sai chữ ký [NOT-TOKEN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: JWT sai chữ ký. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT sai signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT sai signature>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-TOKEN-0034 — POST /api/notifications/device-tokens — Xác thực & Role: JWT hợp lệ nhưng thiếu claim NameIdentifier/sub [NOT-TOKEN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0034 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: JWT hợp lệ nhưng thiếu claim NameIdentifier/sub [NOT-TOKEN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: JWT hợp lệ nhưng thiếu claim NameIdentifier/sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT không có nameid/sub>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với JSON `ApiResponse.Fail("Unauthorized.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-TOKEN-0035 — POST /api/notifications/device-tokens — Xác thực & Role: JWT có sub không phải số nguyên (`sub='guest'`) [NOT-TOKEN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0035 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: JWT có sub không phải số nguyên (`sub='guest'`) [NOT-TOKEN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: JWT có sub không phải số nguyên (`sub='guest'`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT sub='guest'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT sub='guest'>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với JSON `ApiResponse.Fail("Unauthorized.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-TOKEN-0036 — POST /api/notifications/device-tokens — Xác thực & Role: Member còn hạn đăng ký token hợp lệ [NOT-TOKEN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0036 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Member còn hạn đăng ký token hợp lệ [NOT-TOKEN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Member còn hạn đăng ký token hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT UserId=2001, Role=MEMBER>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu 1 dòng `UserId=2001, Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-TOKEN-0037 — POST /api/notifications/device-tokens — Xác thực & Role: Member đã hết hạn VIP vẫn đăng ký được token để nhận nhắc gia hạn [NOT-TOKEN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0037 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Member đã hết hạn VIP vẫn đăng ký được token để nhận nhắc gia hạn [NOT-TOKEN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Member đã hết hạn VIP vẫn đăng ký được token để nhận nhắc gia hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT UserId=2003, Role=MEMBER (expired)>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu 1 dòng `UserId=2003`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-TOKEN-0038 — POST /api/notifications/device-tokens — Xác thực & Role: Chef đăng ký device token [NOT-TOKEN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0038 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Chef đăng ký device token [NOT-TOKEN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Chef đăng ký device token. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT UserId=2004, Role=CHEF>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu 1 dòng `UserId=2004`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-TOKEN-0039 — POST /api/notifications/device-tokens — Xác thực & Role: Admin đăng ký device token [NOT-TOKEN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0039 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Admin đăng ký device token [NOT-TOKEN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Admin đăng ký device token. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT UserId=9001, Role=ADMIN>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu 1 dòng `UserId=9001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-TOKEN-0040 — POST /api/notifications/device-tokens — Xác thực & Role: Tài khoản FREE đăng ký device token (nhận broadcast ALL) [NOT-TOKEN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0040 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Xác thực & Role: Tài khoản FREE đăng ký device token (nhận broadcast ALL) [NOT-TOKEN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân quyền đăng ký FCM device token khi: Tài khoản FREE đăng ký device token (nhận broadcast ALL). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Bearer <JWT UserId=2005, Role=FREE>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: `{"token":"fcm-qa-token-001","platform":"WEB"}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số bản ghi trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Auth: Bearer <JWT UserId=2005, Role=FREE>; Payload: `{"token":"fcm-qa-token-001","platform":"WEB"}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu 1 dòng `UserId=2005`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.RegisterDeviceToken; NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-TOKEN-0041 — POST /api/notifications/device-tokens — Biên Token: Token rỗng `""` [NOT-TOKEN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0041 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token rỗng `""` [NOT-TOKEN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token rỗng `""`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=""`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='A valid device token (1-512 characters) is required.'`; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-TOKEN-0042 — POST /api/notifications/device-tokens — Biên Token: Token chỉ gồm khoảng trắng `"   "` [NOT-TOKEN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0042 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token chỉ gồm khoảng trắng `"   "` [NOT-TOKEN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token chỉ gồm khoảng trắng `"   "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="   ", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="   "`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request sau khi `.Trim()`; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-TOKEN-0043 — POST /api/notifications/device-tokens — Biên Token: Token gồm tab và xuống dòng `"\t\r\n"` [NOT-TOKEN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0043 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token gồm tab và xuống dòng `"\t\r\n"` [NOT-TOKEN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token gồm tab và xuống dòng `"\t\r\n"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="\t\r\n", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="\t\r\n"`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-TOKEN-0044 — POST /api/notifications/device-tokens — Biên Token: Token = null trong JSON [NOT-TOKEN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0044 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token = null trong JSON [NOT-TOKEN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token = null trong JSON. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=null, platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=null`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; không ném NullReferenceException; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-TOKEN-0045 — POST /api/notifications/device-tokens — Biên Token: Bỏ thuộc tính `token` khỏi JSON (`{"platform":"WEB"}`) [NOT-TOKEN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0045 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Bỏ thuộc tính `token` khỏi JSON (`{"platform":"WEB"}`) [NOT-TOKEN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Bỏ thuộc tính `token` khỏi JSON (`{"platform":"WEB"}`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=OMIT, platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=OMIT`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request do mặc định `string.Empty` không qua kiểm tra độ dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-TOKEN-0046 — POST /api/notifications/device-tokens — Biên Token: Biên dưới hợp lệ: Token dài đúng 1 ký tự `"a"` [NOT-TOKEN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0046 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Biên dưới hợp lệ: Token dài đúng 1 ký tự `"a"` [NOT-TOKEN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Biên dưới hợp lệ: Token dài đúng 1 ký tự `"a"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="a", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="a"`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Token='a'` cho `UserId=2001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-TOKEN-0047 — POST /api/notifications/device-tokens — Biên Token: Token dài 2 ký tự `"ab"` [NOT-TOKEN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0047 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token dài 2 ký tự `"ab"` [NOT-TOKEN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token dài 2 ký tự `"ab"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="ab", platform='ANDROID'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="ab"`, `platform='ANDROID'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Token='ab', Platform='ANDROID'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-TOKEN-0048 — POST /api/notifications/device-tokens — Biên Token: Token định dạng thực tế FCM (163 ký tự chứa dấu hai chấm, gạch ngang, gạch dưới) [NOT-TOKEN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0048 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token định dạng thực tế FCM (163 ký tự chứa dấu hai chấm, gạch ngang, gạch dưới) [NOT-TOKEN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token định dạng thực tế FCM (163 ký tự chứa dấu hai chấm, gạch ngang, gạch dưới). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="fcmProjectId_APA91bH-qa_test_token:0123456789abcdef_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="fcmProjectId_APA91bH-qa_test_token:0123456789abcdef_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu nguyên vẹn chuỗi FCM registration token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-TOKEN-0049 — POST /api/notifications/device-tokens — Biên Token: Token có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-TOKEN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0049 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token có khoảng trắng đầu/cuối được Trim trước khi lưu [NOT-TOKEN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token có khoảng trắng đầu/cuối được Trim trước khi lưu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="  fcm-trimmed-token-01  ", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="  fcm-trimmed-token-01  "`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cột `Token` trong DB lưu `'fcm-trimmed-token-01'` (không còn khoảng trắng biên). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-TOKEN-0050 — POST /api/notifications/device-tokens — Biên Token: Biên trên hợp lệ: Token dài đúng 512 ký tự [NOT-TOKEN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0050 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Biên trên hợp lệ: Token dài đúng 512 ký tự [NOT-TOKEN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Biên trên hợp lệ: Token dài đúng 512 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=repeat("T", 512), platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=repeat("T", 512)`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu thành công chuỗi đúng 512 ký tự (khớp `HasMaxLength(512)`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-TOKEN-0051 — POST /api/notifications/device-tokens — Biên Token: Biên 512 ký tự kèm khoảng trắng bao ngoài (516 ký tự thô -> Trim còn 512) [NOT-TOKEN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0051 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Biên 512 ký tự kèm khoảng trắng bao ngoài (516 ký tự thô -> Trim còn 512) [NOT-TOKEN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Biên 512 ký tự kèm khoảng trắng bao ngoài (516 ký tự thô -> Trim còn 512). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="  " + repeat("T", 512) + "  ", platform='ANDROID'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="  " + repeat("T", 512) + "  "`, `platform='ANDROID'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK vì `.Trim()` thực hiện trước khi kiểm tra `token.Length > 512`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-TOKEN-0052 — POST /api/notifications/device-tokens — Biên Token: Vượt biên trên: Token dài 513 ký tự [NOT-TOKEN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0052 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Vượt biên trên: Token dài 513 ký tự [NOT-TOKEN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Vượt biên trên: Token dài 513 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=repeat("T", 513), platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=repeat("T", 513)`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='A valid device token (1-512 characters) is required.'`; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-TOKEN-0053 — POST /api/notifications/device-tokens — Biên Token: Token quá dài 1024 ký tự [NOT-TOKEN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0053 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token quá dài 1024 ký tự [NOT-TOKEN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token quá dài 1024 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=repeat("T", 1024), platform='ANDROID'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=repeat("T", 1024)`, `platform='ANDROID'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; không chạm giới hạn cắt chuỗi SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-TOKEN-0054 — POST /api/notifications/device-tokens — Biên Token: Token chứa ký tự Unicode trong phạm vi 512 ký tự [NOT-TOKEN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0054 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Token chứa ký tự Unicode trong phạm vi 512 ký tự [NOT-TOKEN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Token chứa ký tự Unicode trong phạm vi 512 ký tự. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token="fcm-thiết-bị-qa-01", platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token="fcm-thiết-bị-qa-01"`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu đúng chuỗi vào cột `nvarchar(512)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-TOKEN-0055 — POST /api/notifications/device-tokens — Biên Token: Payload JSON sai cú pháp (`{"token":`) [NOT-TOKEN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0055 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Biên Token: Payload JSON sai cú pháp (`{"token":`) [NOT-TOKEN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuẩn hóa và giới hạn độ dài `1..512` của `Token` khi: Payload JSON sai cú pháp (`{"token":`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token=MALFORMED_JSON, platform='WEB'. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Token` và số dòng trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `POST /api/notifications/device-tokens`; Input: `token=MALFORMED_JSON`, `platform='WEB'`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request từ ASP.NET model binder; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; NotificationDbContext (HasMaxLength 512). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-TOKEN-0056 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"WEB"` [NOT-TOKEN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0056 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"WEB"` [NOT-TOKEN-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform chuẩn chữ hoa `"WEB"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="WEB". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="WEB"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-TOKEN-0057 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"ANDROID"` [NOT-TOKEN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0057 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chuẩn chữ hoa `"ANDROID"` [NOT-TOKEN-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform chuẩn chữ hoa `"ANDROID"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="ANDROID". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="ANDROID"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='ANDROID'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-TOKEN-0058 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"web"` -> chuẩn hóa thành `"WEB"` [NOT-TOKEN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0058 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"web"` -> chuẩn hóa thành `"WEB"` [NOT-TOKEN-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform chữ thường `"web"` -> chuẩn hóa thành `"WEB"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="web". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="web"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-TOKEN-0059 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"android"` -> chuẩn hóa thành `"ANDROID"` [NOT-TOKEN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0059 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chữ thường `"android"` -> chuẩn hóa thành `"ANDROID"` [NOT-TOKEN-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform chữ thường `"android"` -> chuẩn hóa thành `"ANDROID"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="android". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="android"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='ANDROID'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-TOKEN-0060 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"WeB"` [NOT-TOKEN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0060 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"WeB"` [NOT-TOKEN-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform pha hoa thường `"WeB"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="WeB". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="WeB"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-TOKEN-0061 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"AnDrOiD"` [NOT-TOKEN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0061 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform pha hoa thường `"AnDrOiD"` [NOT-TOKEN-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform pha hoa thường `"AnDrOiD"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="AnDrOiD". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="AnDrOiD"`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='ANDROID'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-TOKEN-0062 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  web  "` [NOT-TOKEN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0062 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  web  "` [NOT-TOKEN-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform có khoảng trắng bao ngoài `"  web  "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="  web  ". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="  web  "`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `.Trim().ToUpperInvariant()` chuẩn hóa thành `'WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-TOKEN-0063 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  android  "` [NOT-TOKEN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0063 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform có khoảng trắng bao ngoài `"  android  "` [NOT-TOKEN-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform có khoảng trắng bao ngoài `"  android  "`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="  android  ". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="  android  "`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chuẩn hóa thành `'ANDROID'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-TOKEN-0064 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Bỏ thuộc tính `platform` khỏi JSON -> nhận mặc định DTO `"WEB"` [NOT-TOKEN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0064 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Bỏ thuộc tính `platform` khỏi JSON -> nhận mặc định DTO `"WEB"` [NOT-TOKEN-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Bỏ thuộc tính `platform` khỏi JSON -> nhận mặc định DTO `"WEB"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform=OMIT. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform=OMIT`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; DTO khởi tạo mặc định `Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-TOKEN-0065 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": null` -> toán tử `?? "WEB"` gán mặc định `"WEB"` [NOT-TOKEN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0065 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": null` -> toán tử `?? "WEB"` gán mặc định `"WEB"` [NOT-TOKEN-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Gửi `"platform": null` -> toán tử `?? "WEB"` gán mặc định `"WEB"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform=null. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform=null`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; lưu `Platform='WEB'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Đối chiếu dòng 115: `(request.Platform ?? "WEB").Trim().ToUpperInvariant()`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-TOKEN-0066 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": ""` (chuỗi rỗng khác null!) -> bị từ chối 400 [NOT-TOKEN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0066 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": ""` (chuỗi rỗng khác null!) -> bị từ chối 400 [NOT-TOKEN-0066] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Gửi `"platform": ""` (chuỗi rỗng khác null!) -> bị từ chối 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform=""`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Platform must be either WEB or ANDROID.'`; 0 dòng DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Lưu ý contract: `""` khác `null` nên sau Trim ra rỗng và bị chặn. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-TOKEN-0067 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": "   "` (chỉ khoảng trắng) -> bị từ chối 400 [NOT-TOKEN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0067 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Gửi `"platform": "   "` (chỉ khoảng trắng) -> bị từ chối 400 [NOT-TOKEN-0067] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Gửi `"platform": "   "` (chỉ khoảng trắng) -> bị từ chối 400. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="   ". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="   "`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Platform must be either WEB or ANDROID.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-TOKEN-0068 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"IOS"` [NOT-TOKEN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0068 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"IOS"` [NOT-TOKEN-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"IOS"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="IOS". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="IOS"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Platform must be either WEB or ANDROID.'`; không lưu DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-TOKEN-0069 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"ios"` chữ thường [NOT-TOKEN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0069 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"ios"` chữ thường [NOT-TOKEN-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"ios"` chữ thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="ios". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="ios"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-TOKEN-0070 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"DESKTOP"` [NOT-TOKEN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0070 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"DESKTOP"` [NOT-TOKEN-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"DESKTOP"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="DESKTOP". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="DESKTOP"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-TOKEN-0071 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"WINDOWS"` [NOT-TOKEN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0071 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"WINDOWS"` [NOT-TOKEN-0071] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"WINDOWS"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="WINDOWS". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="WINDOWS"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-TOKEN-0072 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"MACOS"` [NOT-TOKEN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0072 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"MACOS"` [NOT-TOKEN-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"MACOS"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="MACOS". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="MACOS"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-TOKEN-0073 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"CHROME"` [NOT-TOKEN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0073 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"CHROME"` [NOT-TOKEN-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"CHROME"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="CHROME". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="CHROME"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-TOKEN-0074 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"HUAWEI"` [NOT-TOKEN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0074 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform không hỗ trợ `"HUAWEI"` [NOT-TOKEN-0074] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform không hỗ trợ `"HUAWEI"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="HUAWEI". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="HUAWEI"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-TOKEN-0075 — POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chứa chuỗi SQL/XSS sentinel `"WEB'; DROP TABLE--"` [NOT-TOKEN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0075 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Chuẩn hóa Platform: Platform chứa chuỗi SQL/XSS sentinel `"WEB'; DROP TABLE--"` [NOT-TOKEN-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh kiểm tra allowlist `WEB \| ANDROID` cho trường `Platform` khi: Platform chứa chuỗi SQL/XSS sentinel `"WEB'; DROP TABLE--"`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bảng `NotificationDeviceTokens` rỗng. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: token='fcm-plat-test-01', platform="WEB'; DROP TABLE--". 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra giá trị cột `Platform` hoặc xác nhận 0 dòng được tạo khi lỗi 400. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Payload: `token='fcm-plat-test-01'`, `platform="WEB'; DROP TABLE--"`. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request từ allowlist `is not ("WEB" or "ANDROID")`; DB an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-TOKEN-0076 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký mới lần đầu tạo đúng CreatedAtUtc == UpdatedAtUtc [NOT-TOKEN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0076 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký mới lần đầu tạo đúng CreatedAtUtc == UpdatedAtUtc [NOT-TOKEN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Đăng ký mới lần đầu tạo đúng CreatedAtUtc == UpdatedAtUtc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB rỗng; User 2001 đăng ký `tok-new-1` (`WEB`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: DB rỗng; User 2001 đăng ký `tok-new-1` (`WEB`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `NotificationDeviceTokens` có 1 dòng với `UserId=2001, Token='tok-new-1', Platform='WEB'` và `CreatedAtUtc == UpdatedAtUtc`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-TOKEN-0077 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token cho cùng User 2001 giữ nguyên CreatedAtUtc và chỉ nâng UpdatedAtUtc [NOT-TOKEN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0077 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token cho cùng User 2001 giữ nguyên CreatedAtUtc và chỉ nâng UpdatedAtUtc [NOT-TOKEN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Đăng ký lại cùng token cho cùng User 2001 giữ nguyên CreatedAtUtc và chỉ nâng UpdatedAtUtc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-same-1` của User 2001 tạo lúc `T0`; sau 5 phút User 2001 gửi lại `tok-same-1` (`WEB`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Seed `tok-same-1` của User 2001 tạo lúc `T0`; sau 5 phút User 2001 gửi lại `tok-same-1` (`WEB`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; tổng số dòng vẫn là 1 (không nhân đôi), `CreatedAtUtc` giữ nguyên `T0`, `UpdatedAtUtc` cập nhật lên thời điểm mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-TOKEN-0078 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token kèm khoảng trắng biên vẫn khớp bản ghi cũ (không tạo bản ghi thứ hai) [NOT-TOKEN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0078 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Đăng ký lại cùng token kèm khoảng trắng biên vẫn khớp bản ghi cũ (không tạo bản ghi thứ hai) [NOT-TOKEN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Đăng ký lại cùng token kèm khoảng trắng biên vẫn khớp bản ghi cũ (không tạo bản ghi thứ hai). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-trim-1` cho User 2001; gửi lại `"  tok-trim-1  "`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Seed `tok-trim-1` cho User 2001; gửi lại `"  tok-trim-1  "`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `.Trim()` khớp dòng hiện có, bảng vẫn chỉ có đúng 1 dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-TOKEN-0079 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Cùng User 2001 cập nhật Platform từ WEB sang ANDROID trên token đã tồn tại [NOT-TOKEN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0079 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Cùng User 2001 cập nhật Platform từ WEB sang ANDROID trên token đã tồn tại [NOT-TOKEN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Cùng User 2001 cập nhật Platform từ WEB sang ANDROID trên token đã tồn tại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-switch-plat` (`UserId=2001, Platform='WEB'`); User 2001 đăng ký lại với `Platform='ANDROID'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Seed `tok-switch-plat` (`UserId=2001, Platform='WEB'`); User 2001 đăng ký lại với `Platform='ANDROID'`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; dòng hiện có cập nhật `Platform='ANDROID'`, không vi phạm unique index `IX_NotificationDeviceTokens_Token`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-TOKEN-0080 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu (Ownership Transfer): User 2002 đăng nhập trên trình duyệt cũ của User 2001 [NOT-TOKEN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0080 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu (Ownership Transfer): User 2002 đăng nhập trên trình duyệt cũ của User 2001 [NOT-TOKEN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Chuyển quyền sở hữu (Ownership Transfer): User 2002 đăng nhập trên trình duyệt cũ của User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-shared-browser` đang thuộc `UserId=2001` (`WEB`); User 2002 gửi `POST /device-tokens` với cùng `tok-shared-browser`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Seed `tok-shared-browser` đang thuộc `UserId=2001` (`WEB`); User 2002 gửi `POST /device-tokens` với cùng `tok-shared-browser`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; dòng duy nhất đổi `UserId` từ `2001` sang `2002` sạch sẽ, đảm bảo thông báo riêng của User 2001 không còn bắn về thiết bị này. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-TOKEN-0081 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu từ Member sang Admin trên cùng thiết bị rồi kiểm tra push-status [NOT-TOKEN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0081 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu từ Member sang Admin trên cùng thiết bị rồi kiểm tra push-status [NOT-TOKEN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Chuyển quyền sở hữu từ Member sang Admin trên cùng thiết bị rồi kiểm tra push-status. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-admin-takeover` thuộc User 2001 (`WEB`); Admin 9001 đăng ký lại cùng token với `ANDROID`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Seed `tok-admin-takeover` thuộc User 2001 (`WEB`); Admin 9001 đăng ký lại cùng token với `ANDROID`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `RegisteredDeviceCount` vẫn bằng 1, `WebDeviceCount=0`, `AndroidDeviceCount=1`, `UserId=9001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-TOKEN-0082 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu qua lại A -> B -> A vẫn duy trì đúng 1 bản ghi duy nhất [NOT-TOKEN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0082 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Chuyển quyền sở hữu qua lại A -> B -> A vẫn duy trì đúng 1 bản ghi duy nhất [NOT-TOKEN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Chuyển quyền sở hữu qua lại A -> B -> A vẫn duy trì đúng 1 bản ghi duy nhất. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 đăng ký `tok-bounce` -> User 2002 đăng ký `tok-bounce` -> User 2001 đăng ký lại `tok-bounce`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 đăng ký `tok-bounce` -> User 2002 đăng ký `tok-bounce` -> User 2001 đăng ký lại `tok-bounce`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | Cả 3 lần trả HTTP 200 OK; cuối cùng chỉ có 1 dòng thuộc `UserId=2001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-TOKEN-0083 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký đồng thời 2 thiết bị khác nhau (1 Laptop WEB + 1 Điện thoại ANDROID) [NOT-TOKEN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0083 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký đồng thời 2 thiết bị khác nhau (1 Laptop WEB + 1 Điện thoại ANDROID) [NOT-TOKEN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Một User đăng ký đồng thời 2 thiết bị khác nhau (1 Laptop WEB + 1 Điện thoại ANDROID). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 đăng ký `tok-web-laptop` (`WEB`) rồi đăng ký tiếp `tok-android-phone` (`ANDROID`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 đăng ký `tok-web-laptop` (`WEB`) rồi đăng ký tiếp `tok-android-phone` (`ANDROID`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; User 2001 sở hữu cả 2 dòng token độc lập trong DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-TOKEN-0084 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký 5 trình duyệt WEB khác nhau [NOT-TOKEN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0084 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Một User đăng ký 5 trình duyệt WEB khác nhau [NOT-TOKEN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Một User đăng ký 5 trình duyệt WEB khác nhau. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 lần lượt đăng ký `tok-w1`..`tok-w5` (`WEB`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 lần lượt đăng ký `tok-w1`..`tok-w5` (`WEB`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả 5 token cùng gắn `UserId=2001` và đều nhận multicast khi có thông báo mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-TOKEN-0085 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Hai User khác nhau đăng ký hai token khác nhau cùng lúc [NOT-TOKEN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0085 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Hai User khác nhau đăng ký hai token khác nhau cùng lúc [NOT-TOKEN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Hai User khác nhau đăng ký hai token khác nhau cùng lúc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 đăng ký `tok-u2001` và User 2002 đăng ký `tok-u2002` song song. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 đăng ký `tok-u2001` và User 2002 đăng ký `tok-u2002` song song; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | Cả hai trả HTTP 200 OK; DB có 2 dòng tách biệt đúng chủ sở hữu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-TOKEN-0086 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Phân biệt chữ hoa/thường trên chuỗi FCM token (token có case khác nhau là 2 token riêng) [NOT-TOKEN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0086 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Phân biệt chữ hoa/thường trên chuỗi FCM token (token có case khác nhau là 2 token riêng) [NOT-TOKEN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Phân biệt chữ hoa/thường trên chuỗi FCM token (token có case khác nhau là 2 token riêng). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 đăng ký `tok-CaseSensitive-abc` và `tok-casesensitive-ABC` trên bộ nhớ/collation phân biệt token. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 đăng ký `tok-CaseSensitive-abc` và `tok-casesensitive-ABC` trên bộ nhớ/collation phân biệt token; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | FCM token không bị ép `.ToUpperInvariant()` (chỉ `Platform` bị uppercase); chuỗi `Token` bảo toàn nguyên bản chữ hoa/thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-TOKEN-0087 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Bỏ qua trường thừa `userId` trong JSON body để chống gán trộm token cho tài khoản khác [NOT-TOKEN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0087 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Bỏ qua trường thừa `userId` trong JSON body để chống gán trộm token cho tài khoản khác [NOT-TOKEN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Bỏ qua trường thừa `userId` trong JSON body để chống gán trộm token cho tài khoản khác. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 gửi `{"token":"tok-spoof","platform":"WEB","userId":9001}`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 gửi `{"token":"tok-spoof","platform":"WEB","userId":9001}`; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `UserId` trong DB được gán bằng `2001` từ JWT claim, không bị gán thành `9001`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-TOKEN-0088 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Kiểm tra thông điệp phản hồi chuẩn khi đăng ký thành công [NOT-TOKEN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0088 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Kiểm tra thông điệp phản hồi chuẩn khi đăng ký thành công [NOT-TOKEN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Kiểm tra thông điệp phản hồi chuẩn khi đăng ký thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 đăng ký `tok-msg-check` (`WEB`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 2001 đăng ký `tok-msg-check` (`WEB`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON trả `{"success":true,"message":"Device push token registered.","data":true}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-TOKEN-0089 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Sai HTTP method: PUT /api/notifications/device-tokens [NOT-TOKEN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0089 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Sai HTTP method: PUT /api/notifications/device-tokens [NOT-TOKEN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Sai HTTP method: PUT /api/notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi `PUT /api/notifications/device-tokens` với body hợp lệ. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Gửi `PUT /api/notifications/device-tokens` với body hợp lệ; Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; DB không thêm dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-TOKEN-0090 — POST /api/notifications/device-tokens — Upsert & Sở hữu: Token đăng ký của User chưa từng có trong bảng NotificationRecipients sẽ được tính vào broadcast ALL [NOT-TOKEN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0090 |
| 3 | **Tên kiểm thử** | POST /api/notifications/device-tokens — Upsert & Sở hữu: Token đăng ký của User chưa từng có trong bảng NotificationRecipients sẽ được tính vào broadcast ALL [NOT-TOKEN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra quy tắc lưu trữ duy nhất và chuyển giao quyền sở hữu FCM token: Token đăng ký của User chưa từng có trong bảng NotificationRecipients sẽ được tính vào broadcast ALL. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 4444 chưa có dòng trong `NotificationRecipients`, đăng ký `tok-device-only-4444` (`ANDROID`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT theo actor trong kịch bản>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/device-tokens` với dữ liệu: JSON RegisterDeviceTokenRequest theo kịch bản. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu số bản ghi, `UserId`, `Platform`, `CreatedAtUtc`, `UpdatedAtUtc` trong `NotificationDeviceTokens`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User 4444 chưa có dòng trong `NotificationRecipients`, đăng ký `tok-device-only-4444` (`ANDROID`); Route: `POST /api/notifications/device-tokens`. |
| 8 | **Kết quả mong đợi** | Đăng ký trả HTTP 200 OK; khi Admin gửi broadcast `Audience='ALL'`, `ResolveAudienceUserIdsAsync` union `DeviceTokens` nên User 4444 vẫn nhận được thông báo! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.RegisterDeviceTokenAsync; ResolveAudienceUserIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-TOKEN-0091 — DELETE /api/notifications/device-tokens — Xác thực: Không gửi Authorization header [NOT-TOKEN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0091 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xác thực: Không gửi Authorization header [NOT-TOKEN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xác thực: Không gửi Authorization header. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Không gửi Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xác thực: Không gửi Authorization header; Auth: Không gửi Authorization; URL: `DELETE /api/notifications/device-tokens?token=tok-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; token `tok-1` trong DB không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-TOKEN-0092 — DELETE /api/notifications/device-tokens — Xác thực: JWT đã hết hạn [NOT-TOKEN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0092 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xác thực: JWT đã hết hạn [NOT-TOKEN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xác thực: JWT đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer <JWT hết hạn>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xác thực: JWT đã hết hạn; Auth: Bearer <JWT hết hạn>; URL: `DELETE /api/notifications/device-tokens?token=tok-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; token vẫn còn nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-TOKEN-0093 — DELETE /api/notifications/device-tokens — Xác thực: JWT sai chữ ký [NOT-TOKEN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0093 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xác thực: JWT sai chữ ký [NOT-TOKEN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xác thực: JWT sai chữ ký. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer <JWT sai signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xác thực: JWT sai chữ ký; Auth: Bearer <JWT sai signature>; URL: `DELETE /api/notifications/device-tokens?token=tok-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-TOKEN-0094 — DELETE /api/notifications/device-tokens — Xác thực: JWT thiếu claim NameIdentifier/sub [NOT-TOKEN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0094 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xác thực: JWT thiếu claim NameIdentifier/sub [NOT-TOKEN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xác thực: JWT thiếu claim NameIdentifier/sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer <JWT thiếu nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xác thực: JWT thiếu claim NameIdentifier/sub; Auth: Bearer <JWT thiếu nameid/sub>; URL: `DELETE /api/notifications/device-tokens?token=tok-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với JSON `ApiResponse.Fail("Unauthorized.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-TOKEN-0095 — DELETE /api/notifications/device-tokens — Xác thực: JWT có sub không parse được sang int (`sub='nan'`) [NOT-TOKEN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0095 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xác thực: JWT có sub không parse được sang int (`sub='nan'`) [NOT-TOKEN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xác thực: JWT có sub không parse được sang int (`sub='nan'`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer <JWT sub='nan'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xác thực: JWT có sub không parse được sang int (`sub='nan'`); Auth: Bearer <JWT sub='nan'>; URL: `DELETE /api/notifications/device-tokens?token=tok-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với JSON `ApiResponse.Fail("Unauthorized.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-TOKEN-0096 — DELETE /api/notifications/device-tokens — Hủy đăng ký qua query string chuẩn `?token=tok-web-1` (kiểu Axios/Retrofit) [NOT-TOKEN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0096 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hủy đăng ký qua query string chuẩn `?token=tok-web-1` (kiểu Axios/Retrofit) [NOT-TOKEN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hủy đăng ký qua query string chuẩn `?token=tok-web-1` (kiểu Axios/Retrofit). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hủy đăng ký qua query string chuẩn `?token=tok-web-1` (kiểu Axios/Retrofit); Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `message='Device push token removed.'`; dòng `tok-web-1` của User 2001 bị xóa khỏi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-TOKEN-0097 — DELETE /api/notifications/device-tokens — Hủy đăng ký token ANDROID qua query string [NOT-TOKEN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0097 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hủy đăng ký token ANDROID qua query string [NOT-TOKEN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hủy đăng ký token ANDROID qua query string. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-and-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hủy đăng ký token ANDROID qua query string; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-and-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; dòng `tok-and-1` bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-TOKEN-0098 — DELETE /api/notifications/device-tokens — Query string có khoảng trắng bao ngoài `?token=%20%20tok-web-1%20%20` [NOT-TOKEN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0098 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string có khoảng trắng bao ngoài `?token=%20%20tok-web-1%20%20` [NOT-TOKEN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string có khoảng trắng bao ngoài `?token=%20%20tok-web-1%20%20`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=%20%20tok-web-1%20%20` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string có khoảng trắng bao ngoài `?token=%20%20tok-web-1%20%20`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=%20%20tok-web-1%20%20`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `.Trim()` chuẩn hóa khớp `tok-web-1` và xóa thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-TOKEN-0099 — DELETE /api/notifications/device-tokens — Query string chứa ký tự đặc biệt FCM (`:`, `-`, `_`) đã URL-encode [NOT-TOKEN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0099 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string chứa ký tự đặc biệt FCM (`:`, `-`, `_`) đã URL-encode [NOT-TOKEN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string chứa ký tự đặc biệt FCM (`:`, `-`, `_`) đã URL-encode. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=proj%3AAPA91b_test-01` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string chứa ký tự đặc biệt FCM (`:`, `-`, `_`) đã URL-encode; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=proj%3AAPA91b_test-01`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; giải mã URL khớp `proj:APA91b_test-01` và xóa đúng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-TOKEN-0100 — DELETE /api/notifications/device-tokens — Query string rỗng `?token=` và không có JSON body [NOT-TOKEN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0100 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string rỗng `?token=` và không có JSON body [NOT-TOKEN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string rỗng `?token=` và không có JSON body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string rỗng `?token=` và không có JSON body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`; không xóa token nào của User 2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-TOKEN-0101 — DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20%20%20` và không có body [NOT-TOKEN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0101 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20%20%20` và không có body [NOT-TOKEN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string chỉ có khoảng trắng `?token=%20%20%20` và không có body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=%20%20%20` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string chỉ có khoảng trắng `?token=%20%20%20` và không có body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=%20%20%20`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-TOKEN-0102 — DELETE /api/notifications/device-tokens — Không gửi cả query string lẫn body [NOT-TOKEN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0102 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không gửi cả query string lẫn body [NOT-TOKEN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không gửi cả query string lẫn body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không gửi cả query string lẫn body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-TOKEN-0103 — DELETE /api/notifications/device-tokens — Member đã hết hạn VIP vẫn hủy được device token khi logout [NOT-TOKEN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0103 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Member đã hết hạn VIP vẫn hủy được device token khi logout [NOT-TOKEN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Member đã hết hạn VIP vẫn hủy được device token khi logout. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2003 (expired); chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-u2003` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Member đã hết hạn VIP vẫn hủy được device token khi logout; Auth: Bearer User 2003 (expired); URL: `DELETE /api/notifications/device-tokens?token=tok-u2003`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; xóa sạch token khi đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-TOKEN-0104 — DELETE /api/notifications/device-tokens — Admin hủy device token của chính mình qua query [NOT-TOKEN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0104 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Admin hủy device token của chính mình qua query [NOT-TOKEN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Admin hủy device token của chính mình qua query. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer Admin 9001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-admin` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Admin hủy device token của chính mình qua query; Auth: Bearer Admin 9001; URL: `DELETE /api/notifications/device-tokens?token=tok-admin`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; xóa dòng `tok-admin`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-TOKEN-0105 — DELETE /api/notifications/device-tokens — Chef hủy device token của chính mình qua query [NOT-TOKEN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0105 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Chef hủy device token của chính mình qua query [NOT-TOKEN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Chef hủy device token của chính mình qua query. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer Chef 2004; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-chef` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Chef hủy device token của chính mình qua query; Auth: Bearer Chef 2004; URL: `DELETE /api/notifications/device-tokens?token=tok-chef`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; xóa dòng `tok-chef`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-TOKEN-0106 — DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body `{"token":"tok-web-1"}` với `Content-Type: application/json` [NOT-TOKEN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0106 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body `{"token":"tok-web-1"}` với `Content-Type: application/json` [NOT-TOKEN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hủy đăng ký qua JSON body `{"token":"tok-web-1"}` với `Content-Type: application/json`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"tok-web-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hủy đăng ký qua JSON body `{"token":"tok-web-1"}` với `Content-Type: application/json`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"tok-web-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; nhánh `Request.ReadFromJsonAsync<UnregisterDeviceTokenRequest>` đọc và xóa đúng `tok-web-1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-TOKEN-0107 — DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body với `Content-Type: application/json; charset=utf-8` [NOT-TOKEN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0107 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hủy đăng ký qua JSON body với `Content-Type: application/json; charset=utf-8` [NOT-TOKEN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hủy đăng ký qua JSON body với `Content-Type: application/json; charset=utf-8`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json; charset=utf-8, Body={"token":"tok-web-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hủy đăng ký qua JSON body với `Content-Type: application/json; charset=utf-8`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json; charset=utf-8, Body={"token":"tok-web-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `Request.HasJsonContentType()` trả `true`, xóa thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-TOKEN-0108 — DELETE /api/notifications/device-tokens — JSON body có khoảng trắng quanh token `{"token":"  tok-web-1  "}` [NOT-TOKEN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0108 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — JSON body có khoảng trắng quanh token `{"token":"  tok-web-1  "}` [NOT-TOKEN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: JSON body có khoảng trắng quanh token `{"token":"  tok-web-1  "}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"  tok-web-1  "}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: JSON body có khoảng trắng quanh token `{"token":"  tok-web-1  "}`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"  tok-web-1  "}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `.Trim()` xóa đúng `tok-web-1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-TOKEN-0109 — DELETE /api/notifications/device-tokens — Query string rỗng `?token=` nhưng có JSON body hợp lệ -> fallback sang JSON body thành công [NOT-TOKEN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0109 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string rỗng `?token=` nhưng có JSON body hợp lệ -> fallback sang JSON body thành công [NOT-TOKEN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string rỗng `?token=` nhưng có JSON body hợp lệ -> fallback sang JSON body thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=` với dữ liệu: Content-Type=application/json, Body={"token":"tok-web-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string rỗng `?token=` nhưng có JSON body hợp lệ -> fallback sang JSON body thành công; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=`; Content-Type=application/json, Body={"token":"tok-web-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; vì `IsNullOrWhiteSpace(targetToken)` nên controller đọc tiếp JSON body và xóa `tok-web-1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-TOKEN-0110 — DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20` nhưng có JSON body hợp lệ -> fallback sang JSON body [NOT-TOKEN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0110 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query string chỉ có khoảng trắng `?token=%20` nhưng có JSON body hợp lệ -> fallback sang JSON body [NOT-TOKEN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query string chỉ có khoảng trắng `?token=%20` nhưng có JSON body hợp lệ -> fallback sang JSON body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=%20` với dữ liệu: Content-Type=application/json, Body={"token":"tok-web-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query string chỉ có khoảng trắng `?token=%20` nhưng có JSON body hợp lệ -> fallback sang JSON body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=%20`; Content-Type=application/json, Body={"token":"tok-web-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; fallback sang JSON body thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-TOKEN-0111 — DELETE /api/notifications/device-tokens — Gửi đồng thời cả query `?token=tok-web-1` và JSON body `{"token":"tok-and-1"}` -> ưu tiên query string [NOT-TOKEN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0111 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Gửi đồng thời cả query `?token=tok-web-1` và JSON body `{"token":"tok-and-1"}` -> ưu tiên query string [NOT-TOKEN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Gửi đồng thời cả query `?token=tok-web-1` và JSON body `{"token":"tok-and-1"}` -> ưu tiên query string. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=application/json, Body={"token":"tok-and-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Gửi đồng thời cả query `?token=tok-web-1` và JSON body `{"token":"tok-and-1"}` -> ưu tiên query string; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=application/json, Body={"token":"tok-and-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; controller dùng `tok-web-1` từ query (không đọc body), nên chỉ `tok-web-1` bị xóa còn `tok-and-1` giữ nguyên! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-TOKEN-0112 — DELETE /api/notifications/device-tokens — Query hợp lệ kèm JSON body sai cú pháp -> vẫn thành công vì không cần parse body [NOT-TOKEN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0112 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Query hợp lệ kèm JSON body sai cú pháp -> vẫn thành công vì không cần parse body [NOT-TOKEN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Query hợp lệ kèm JSON body sai cú pháp -> vẫn thành công vì không cần parse body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=application/json, Body={"token":. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Query hợp lệ kèm JSON body sai cú pháp -> vẫn thành công vì không cần parse body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=application/json, Body={"token":. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; vì `targetToken` từ query không rỗng nên bỏ qua `ReadFromJsonAsync`, xóa `tok-web-1` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-TOKEN-0113 — DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` nhưng JSON sai cú pháp `{"token":` [NOT-TOKEN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0113 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` nhưng JSON sai cú pháp `{"token":` [NOT-TOKEN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, `Content-Type: application/json` nhưng JSON sai cú pháp `{"token":`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, `Content-Type: application/json` nhưng JSON sai cú pháp `{"token":`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; bắt `JsonException` và trả `ApiResponse.Fail("Invalid device token request payload.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-TOKEN-0114 — DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body rỗng 0 byte [NOT-TOKEN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0114 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body rỗng 0 byte [NOT-TOKEN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, `Content-Type: application/json` với body rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, `Content-Type: application/json` với body rỗng 0 byte; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; không ném lỗi 500, không xóa token nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-TOKEN-0115 — DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body `null` [NOT-TOKEN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0115 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, `Content-Type: application/json` với body `null` [NOT-TOKEN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, `Content-Type: application/json` với body `null`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body=null. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, `Content-Type: application/json` với body `null`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body=null. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `body?.Token` là `null` -> `'Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-TOKEN-0116 — DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":""}` [NOT-TOKEN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0116 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":""}` [NOT-TOKEN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, JSON body `{"token":""}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":""}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, JSON body `{"token":""}`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":""}. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-TOKEN-0117 — DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":"   "}` [NOT-TOKEN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0117 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, JSON body `{"token":"   "}` [NOT-TOKEN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, JSON body `{"token":"   "}`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"   "}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, JSON body `{"token":"   "}`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"   "}. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-TOKEN-0118 — DELETE /api/notifications/device-tokens — Không có query, JSON body `{}` thiếu thuộc tính token [NOT-TOKEN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0118 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, JSON body `{}` thiếu thuộc tính token [NOT-TOKEN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, JSON body `{}` thiếu thuộc tính token. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, JSON body `{}` thiếu thuộc tính token; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={}. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request; `message='Device token is required.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-TOKEN-0119 — DELETE /api/notifications/device-tokens — Không có query, gửi body JSON nhưng `Content-Type: text/plain` (không phải JSON) [NOT-TOKEN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0119 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, gửi body JSON nhưng `Content-Type: text/plain` (không phải JSON) [NOT-TOKEN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, gửi body JSON nhưng `Content-Type: text/plain` (không phải JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=text/plain, Body={"token":"tok-web-1"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, gửi body JSON nhưng `Content-Type: text/plain` (không phải JSON); Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=text/plain, Body={"token":"tok-web-1"}. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request vì `HasJsonContentType()` trả `false` -> `'Device token is required.'`; `tok-web-1` không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-TOKEN-0120 — DELETE /api/notifications/device-tokens — Không có query, JSON body là mảng `[1,2,3]` sai kiểu object [NOT-TOKEN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0120 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Không có query, JSON body là mảng `[1,2,3]` sai kiểu object [NOT-TOKEN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Không có query, JSON body là mảng `[1,2,3]` sai kiểu object. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body=[1,2,3]. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Không có query, JSON body là mảng `[1,2,3]` sai kiểu object; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body=[1,2,3]. |
| 8 | **Kết quả mong đợi** | HTTP 400 Bad Request (`Invalid device token request payload.`); không gây 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-TOKEN-0121 — DELETE /api/notifications/device-tokens — Cô lập thiết bị cùng User: xóa `tok-web-1` không làm mất `tok-and-1` của cùng User 2001 [NOT-TOKEN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0121 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Cô lập thiết bị cùng User: xóa `tok-web-1` không làm mất `tok-and-1` của cùng User 2001 [NOT-TOKEN-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Cô lập thiết bị cùng User: xóa `tok-web-1` không làm mất `tok-and-1` của cùng User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Cô lập thiết bị cùng User: xóa `tok-web-1` không làm mất `tok-and-1` của cùng User 2001; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `tok-web-1` bị xóa nhưng `tok-and-1` của User 2001 vẫn còn nguyên trong DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-TOKEN-0122 — DELETE /api/notifications/device-tokens — Bảo vệ quyền sở hữu: User 2001 cố xóa token `tok-u2002` đang thuộc User 2002 [NOT-TOKEN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0122 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Bảo vệ quyền sở hữu: User 2001 cố xóa token `tok-u2002` đang thuộc User 2002 [NOT-TOKEN-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Bảo vệ quyền sở hữu: User 2001 cố xóa token `tok-u2002` đang thuộc User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-u2002` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Bảo vệ quyền sở hữu: User 2001 cố xóa token `tok-u2002` đang thuộc User 2002; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-u2002`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (lũy đẳng, không tiết lộ token người khác), nhưng dòng `tok-u2002` của User 2002 KHÔNG bị xóa khỏi DB! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-TOKEN-0123 — DELETE /api/notifications/device-tokens — Bảo vệ sau chuyển quyền sở hữu: User cũ 2001 gọi logout xóa token đã chuyển sang User 2002 [NOT-TOKEN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0123 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Bảo vệ sau chuyển quyền sở hữu: User cũ 2001 gọi logout xóa token đã chuyển sang User 2002 [NOT-TOKEN-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Bảo vệ sau chuyển quyền sở hữu: User cũ 2001 gọi logout xóa token đã chuyển sang User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-transferred-to-2002` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Bảo vệ sau chuyển quyền sở hữu: User cũ 2001 gọi logout xóa token đã chuyển sang User 2002; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-transferred-to-2002`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; vì token hiện có `UserId=2002` nên truy vấn `UserId==2001 && Token==...` không khớp, token của User 2002 vẫn được bảo toàn! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-TOKEN-0124 — DELETE /api/notifications/device-tokens — Admin 9001 gọi DELETE device-tokens với token của Member 2001 cũng không xóa nhầm [NOT-TOKEN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0124 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Admin 9001 gọi DELETE device-tokens với token của Member 2001 cũng không xóa nhầm [NOT-TOKEN-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Admin 9001 gọi DELETE device-tokens với token của Member 2001 cũng không xóa nhầm. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer Admin 9001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Admin 9001 gọi DELETE device-tokens với token của Member 2001 cũng không xóa nhầm; Auth: Bearer Admin 9001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `UnregisterDeviceTokenAsync` lọc theo `UserId` của người gọi (9001) nên token của Member 2001 vẫn còn nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-TOKEN-0125 — DELETE /api/notifications/device-tokens — Chef 2004 cố xóa token của Member 2001 [NOT-TOKEN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0125 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Chef 2004 cố xóa token của Member 2001 [NOT-TOKEN-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Chef 2004 cố xóa token của Member 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer Chef 2004; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Chef 2004 cố xóa token của Member 2001; Auth: Bearer Chef 2004; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; token của Member 2001 không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-TOKEN-0126 — DELETE /api/notifications/device-tokens — Hủy token không tồn tại trong DB (lũy đẳng khi logout nhiều lần) [NOT-TOKEN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0126 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hủy token không tồn tại trong DB (lũy đẳng khi logout nhiều lần) [NOT-TOKEN-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hủy token không tồn tại trong DB (lũy đẳng khi logout nhiều lần). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-never-existed` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hủy token không tồn tại trong DB (lũy đẳng khi logout nhiều lần); Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-never-existed`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `message='Device push token removed.'`, không lỗi 404 để luồng logout client không bị gãy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-TOKEN-0127 — DELETE /api/notifications/device-tokens — Gọi DELETE cùng một token 2 lần liên tiếp [NOT-TOKEN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0127 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Gọi DELETE cùng một token 2 lần liên tiếp [NOT-TOKEN-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Gọi DELETE cùng một token 2 lần liên tiếp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Gọi DELETE cùng một token 2 lần liên tiếp; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Lần 1 xóa bản ghi và trả 200 OK; lần 2 thấy `matches.Count == 0` vẫn trả 200 OK êm ái. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-TOKEN-0128 — DELETE /api/notifications/device-tokens — Hai request DELETE cùng một token gửi song song khi người dùng bấm Logout đúp [NOT-TOKEN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0128 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Hai request DELETE cùng một token gửi song song khi người dùng bấm Logout đúp [NOT-TOKEN-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Hai request DELETE cùng một token gửi song song khi người dùng bấm Logout đúp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Hai request DELETE cùng một token gửi song song khi người dùng bấm Logout đúp; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Không lỗi 500; token được xóa sạch và client nhận phản hồi hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-TOKEN-0129 — DELETE /api/notifications/device-tokens — Đăng ký lại ngay cùng một token vừa mới DELETE [NOT-TOKEN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0129 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Đăng ký lại ngay cùng một token vừa mới DELETE [NOT-TOKEN-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Đăng ký lại ngay cùng một token vừa mới DELETE. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Đăng ký lại ngay cùng một token vừa mới DELETE; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | DELETE trả 200 OK (0 dòng); gọi tiếp `POST /device-tokens` tạo lại dòng mới thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-TOKEN-0130 — DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 WebDeviceCount sau khi DELETE token WEB [NOT-TOKEN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0130 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 WebDeviceCount sau khi DELETE token WEB [NOT-TOKEN-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Kiểm tra `admin/push-status` giảm đúng 1 WebDeviceCount sau khi DELETE token WEB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Kiểm tra `admin/push-status` giảm đúng 1 WebDeviceCount sau khi DELETE token WEB; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Sau khi xóa `tok-web-1`, `GET /admin/push-status` báo `WebDeviceCount` và `RegisteredDeviceCount` giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. NOT-TOKEN-0131 — DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 AndroidDeviceCount sau khi DELETE token ANDROID [NOT-TOKEN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0131 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Kiểm tra `admin/push-status` giảm đúng 1 AndroidDeviceCount sau khi DELETE token ANDROID [NOT-TOKEN-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Kiểm tra `admin/push-status` giảm đúng 1 AndroidDeviceCount sau khi DELETE token ANDROID. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-and-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Kiểm tra `admin/push-status` giảm đúng 1 AndroidDeviceCount sau khi DELETE token ANDROID; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-and-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Sau khi xóa `tok-and-1`, `AndroidDeviceCount` giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. NOT-TOKEN-0132 — DELETE /api/notifications/device-tokens — User chỉ có mặt nhờ DeviceTokens (không có trong Recipients): sau khi DELETE hết token thì không còn nằm trong broadcast ALL [NOT-TOKEN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0132 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — User chỉ có mặt nhờ DeviceTokens (không có trong Recipients): sau khi DELETE hết token thì không còn nằm trong broadcast ALL [NOT-TOKEN-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: User chỉ có mặt nhờ DeviceTokens (không có trong Recipients): sau khi DELETE hết token thì không còn nằm trong broadcast ALL. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 4444; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-u4444` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: User chỉ có mặt nhờ DeviceTokens (không có trong Recipients): sau khi DELETE hết token thì không còn nằm trong broadcast ALL; Auth: Bearer User 4444; URL: `DELETE /api/notifications/device-tokens?token=tok-u4444`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | DELETE trả 200 OK; sau đó Admin broadcast `ALL` không còn tạo thông báo cho User 4444. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. NOT-TOKEN-0133 — DELETE /api/notifications/device-tokens — Phân biệt hoa/thường khi xóa: gửi `?token=TOK-WEB-1` (in hoa) không xóa nhầm `tok-web-1` (in thường) trên store phân biệt case [NOT-TOKEN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0133 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Phân biệt hoa/thường khi xóa: gửi `?token=TOK-WEB-1` (in hoa) không xóa nhầm `tok-web-1` (in thường) trên store phân biệt case [NOT-TOKEN-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Phân biệt hoa/thường khi xóa: gửi `?token=TOK-WEB-1` (in hoa) không xóa nhầm `tok-web-1` (in thường) trên store phân biệt case. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=TOK-WEB-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Phân biệt hoa/thường khi xóa: gửi `?token=TOK-WEB-1` (in hoa) không xóa nhầm `tok-web-1` (in thường) trên store phân biệt case; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=TOK-WEB-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Không ép chữ hoa/thường trên `Token`; chỉ xóa khi khớp chính xác chuỗi token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. NOT-TOKEN-0134 — DELETE /api/notifications/device-tokens — JSON body gửi kèm trường giả `{"token":"tok-u2002","userId":2002}` từ tài khoản 2001 [NOT-TOKEN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0134 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — JSON body gửi kèm trường giả `{"token":"tok-u2002","userId":2002}` từ tài khoản 2001 [NOT-TOKEN-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: JSON body gửi kèm trường giả `{"token":"tok-u2002","userId":2002}` từ tài khoản 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"tok-u2002","userId":2002}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: JSON body gửi kèm trường giả `{"token":"tok-u2002","userId":2002}` từ tài khoản 2001; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"tok-u2002","userId":2002}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK nhưng `tok-u2002` của User 2002 vẫn còn nguyên vì `userId` chỉ lấy từ JWT. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. NOT-TOKEN-0135 — DELETE /api/notifications/device-tokens — Token dài đúng 512 ký tự vẫn xóa được bình thường qua JSON body [NOT-TOKEN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0135 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Token dài đúng 512 ký tự vẫn xóa được bình thường qua JSON body [NOT-TOKEN-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Token dài đúng 512 ký tự vẫn xóa được bình thường qua JSON body. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Token dài đúng 512 ký tự vẫn xóa được bình thường qua JSON body; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; dòng token 512 ký tự của User 2001 được xóa sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. NOT-TOKEN-0136 — DELETE /api/notifications/device-tokens — Token dài >512 ký tự gửi vào DELETE không gây lỗi SQL [NOT-TOKEN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0136 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Token dài >512 ký tự gửi vào DELETE không gây lỗi SQL [NOT-TOKEN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Token dài >512 ký tự gửi vào DELETE không gây lỗi SQL. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens` với dữ liệu: Content-Type=application/json, Body={"token":"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"}. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Token dài >512 ký tự gửi vào DELETE không gây lỗi SQL; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens`; Content-Type=application/json, Body={"token":"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"}. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`matches.Count == 0`); không phát sinh ngoại lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. NOT-TOKEN-0137 — DELETE /api/notifications/device-tokens — Chuỗi SQL injection sentinel trong `?token=' OR 1=1--` [NOT-TOKEN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0137 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Chuỗi SQL injection sentinel trong `?token=' OR 1=1--` [NOT-TOKEN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Chuỗi SQL injection sentinel trong `?token=' OR 1=1--`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=%27%20OR%201%3D1--` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Chuỗi SQL injection sentinel trong `?token=' OR 1=1--`; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=%27%20OR%201%3D1--`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | Truy vấn EF Core tham số hóa an toàn; 0 dòng bị xóa (các token thật `tok-web-1`, `tok-u2002` còn nguyên). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. NOT-TOKEN-0138 — DELETE /api/notifications/device-tokens — Kiểm tra thông điệp JSON chuẩn khi xóa thành công [NOT-TOKEN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0138 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Kiểm tra thông điệp JSON chuẩn khi xóa thành công [NOT-TOKEN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Kiểm tra thông điệp JSON chuẩn khi xóa thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Kiểm tra thông điệp JSON chuẩn khi xóa thành công; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON `{"success":true,"message":"Device push token removed.","data":true}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. NOT-TOKEN-0139 — PATCH /api/notifications/device-tokens — Sai HTTP method: PATCH /api/notifications/device-tokens [NOT-TOKEN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0139 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/device-tokens — Sai HTTP method: PATCH /api/notifications/device-tokens [NOT-TOKEN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Sai HTTP method: PATCH /api/notifications/device-tokens. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Sai HTTP method: PATCH /api/notifications/device-tokens; Auth: Bearer User 2001; URL: `PATCH /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; token không bị xóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. NOT-TOKEN-0140 — DELETE /api/notifications/device-tokens — Xóa token không làm ảnh hưởng đến lịch sử bảng Notifications của User 2001 [NOT-TOKEN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0140 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/device-tokens — Xóa token không làm ảnh hưởng đến lịch sử bảng Notifications của User 2001 [NOT-TOKEN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra luồng hủy liên kết FCM device token (`UnregisterDeviceToken`) khi: Xóa token không làm ảnh hưởng đến lịch sử bảng Notifications của User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed `tok-web-1` (User 2001, WEB), `tok-and-1` (User 2001, ANDROID), `tok-u2002` (User 2002, WEB) và token liên quan theo kịch bản. 2) Thiết lập header xác thực cho request: Bearer User 2001; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/device-tokens?token=tok-web-1` với dữ liệu: Content-Type=none, Body=empty. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra các dòng còn lại trong bảng `NotificationDeviceTokens` và bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Kịch bản: Xóa token không làm ảnh hưởng đến lịch sử bảng Notifications của User 2001; Auth: Bearer User 2001; URL: `DELETE /api/notifications/device-tokens?token=tok-web-1`; Content-Type=none, Body=empty. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; token bị xóa nhưng toàn bộ thông báo cũ trong `Notifications` của User 2001 vẫn giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.UnregisterDeviceToken; NotificationApplicationService.UnregisterDeviceTokenAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. NOT-TOKEN-0141 — FCM Push Dispatcher & Transport — BuildMessages gán đúng Token đăng ký và để Fid = null [NOT-TOKEN-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0141 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages gán đúng Token đăng ký và để Fid = null [NOT-TOKEN-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages gán đúng Token đăng ký và để Fid = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com', tokens=['tok-1']. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com', tokens=['tok-1']. |
| 8 | **Kết quả mong đợi** | Tạo 1 `Message` có `Token='tok-1'`, `Fid=null` (tương thích cả Web getToken lẫn Android token). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. NOT-TOKEN-0142 — FCM Push Dispatcher & Transport — BuildMessages điền đủ 5 khóa chuẩn trong từ điển Data [NOT-TOKEN-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0142 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages điền đủ 5 khóa chuẩn trong từ điển Data [NOT-TOKEN-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages điền đủ 5 khóa chuẩn trong từ điển Data. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: NotificationId=88, Title='Risotto', Message='New dish', TargetUrl='/recipes/42', CreatedAt=2026-12-01T10:00:00Z. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: NotificationId=88, Title='Risotto', Message='New dish', TargetUrl='/recipes/42', CreatedAt=2026-12-01T10:00:00Z. |
| 8 | **Kết quả mong đợi** | `Data` có đúng `notificationId='88'`, `title='Risotto'`, `message='New dish'`, `targetUrl='/recipes/42'`, `createdAt='2026-12-01T10:00:00.0000000Z'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. NOT-TOKEN-0143 — FCM Push Dispatcher & Transport — BuildMessages chuẩn hóa CreatedAt kiểu Unspecified sang UTC ISO-8601 ('O') [NOT-TOKEN-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0143 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages chuẩn hóa CreatedAt kiểu Unspecified sang UTC ISO-8601 ('O') [NOT-TOKEN-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages chuẩn hóa CreatedAt kiểu Unspecified sang UTC ISO-8601 ('O'). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: CreatedAt=DateTime(2026,12,01,10,0,0, Unspecified). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: CreatedAt=DateTime(2026,12,01,10,0,0, Unspecified). |
| 8 | **Kết quả mong đợi** | `Data['createdAt']` kết thúc bằng hậu tố UTC `'Z'`, không bị lệch múi giờ máy chủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. NOT-TOKEN-0144 — FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl = null về '/' trong Data['targetUrl'] [NOT-TOKEN-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0144 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl = null về '/' trong Data['targetUrl'] [NOT-TOKEN-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages fallback TargetUrl = null về '/' trong Data['targetUrl']. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl=null, webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl=null, webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Data['targetUrl'] == '/'` và `Webpush.FcmOptions.Link == 'https://jamesthew.example.com/'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. NOT-TOKEN-0145 — FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl chỉ có khoảng trắng về '/' [NOT-TOKEN-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0145 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages fallback TargetUrl chỉ có khoảng trắng về '/' [NOT-TOKEN-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages fallback TargetUrl chỉ có khoảng trắng về '/'. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='   ', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='   ', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Data['targetUrl'] == '/'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. NOT-TOKEN-0146 — FCM Push Dispatcher & Transport — BuildMessages cấu hình Android Priority = High và ChannelId chuẩn [NOT-TOKEN-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0146 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages cấu hình Android Priority = High và ChannelId chuẩn [NOT-TOKEN-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages cấu hình Android Priority = High và ChannelId chuẩn. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: tokens=['tok-android-1']. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: tokens=['tok-android-1']. |
| 8 | **Kết quả mong đợi** | `Message.Android.Priority == Priority.High` và `Android.Notification.ChannelId == 'jamesthew_culinary_alerts'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. NOT-TOKEN-0147 — FCM Push Dispatcher & Transport — BuildMessages đồng bộ Title và Body trên cả Notification gốc và Android.Notification [NOT-TOKEN-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0147 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages đồng bộ Title và Body trên cả Notification gốc và Android.Notification [NOT-TOKEN-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages đồng bộ Title và Body trên cả Notification gốc và Android.Notification. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Title='Contest Winner', Message='You won!'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Title='Contest Winner', Message='You won!'. |
| 8 | **Kết quả mong đợi** | Cả `Message.Notification` và `Message.Android.Notification` đều mang đúng `Title='Contest Winner'`, `Body='You won!'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. NOT-TOKEN-0148 — FCM Push Dispatcher & Transport — BuildMessages đặt header Webpush Urgency = high [NOT-TOKEN-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0148 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages đặt header Webpush Urgency = high [NOT-TOKEN-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages đặt header Webpush Urgency = high. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: tokens=['tok-web-1']. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: tokens=['tok-web-1']. |
| 8 | **Kết quả mong đợi** | `Message.Webpush.Headers['Urgency'] == 'high'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. NOT-TOKEN-0149 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTPS -> sinh FcmOptions.Link HTTPS đầy đủ [NOT-TOKEN-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0149 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTPS -> sinh FcmOptions.Link HTTPS đầy đủ [NOT-TOKEN-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTPS -> sinh FcmOptions.Link HTTPS đầy đủ. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions.Link == 'https://jamesthew.example.com/recipes/42'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. NOT-TOKEN-0150 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTP localhost -> để FcmOptions = null tránh lỗi SDK [NOT-TOKEN-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0150 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTP localhost -> để FcmOptions = null tránh lỗi SDK [NOT-TOKEN-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl tương đối + LinkBaseUrl HTTP localhost -> để FcmOptions = null tránh lỗi SDK. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42', webLinkBaseUrl='http://localhost:3000'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42', webLinkBaseUrl='http://localhost:3000'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions == null` (Firebase SDK bắt buộc Link phải là HTTPS), nhưng `Data['targetUrl']` vẫn giữ `'/recipes/42'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. NOT-TOKEN-0151 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + không cấu hình LinkBaseUrl (null) -> FcmOptions = null [NOT-TOKEN-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0151 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl tương đối + không cấu hình LinkBaseUrl (null) -> FcmOptions = null [NOT-TOKEN-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl tương đối + không cấu hình LinkBaseUrl (null) -> FcmOptions = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/announcements', webLinkBaseUrl=null. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/announcements', webLinkBaseUrl=null. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions == null`, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. NOT-TOKEN-0152 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl đã là URL tuyệt đối HTTPS -> dùng trực tiếp bất kể LinkBaseUrl [NOT-TOKEN-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0152 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl đã là URL tuyệt đối HTTPS -> dùng trực tiếp bất kể LinkBaseUrl [NOT-TOKEN-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl đã là URL tuyệt đối HTTPS -> dùng trực tiếp bất kể LinkBaseUrl. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='https://cdn.jamesthew.example.com/promo', webLinkBaseUrl=null. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='https://cdn.jamesthew.example.com/promo', webLinkBaseUrl=null. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions.Link == 'https://cdn.jamesthew.example.com/promo'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. NOT-TOKEN-0153 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl là URL tuyệt đối HTTP không mã hóa -> FcmOptions = null [NOT-TOKEN-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0153 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl là URL tuyệt đối HTTP không mã hóa -> FcmOptions = null [NOT-TOKEN-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl là URL tuyệt đối HTTP không mã hóa -> FcmOptions = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='http://insecure.example.com/page', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='http://insecure.example.com/page', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions == null` (chặn link HTTP không an toàn). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. NOT-TOKEN-0154 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng protocol-relative `//evil.example.test` -> FcmOptions = null [NOT-TOKEN-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0154 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng protocol-relative `//evil.example.test` -> FcmOptions = null [NOT-TOKEN-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl dạng protocol-relative `//evil.example.test` -> FcmOptions = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='//evil.example.test/phish', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='//evil.example.test/phish', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | Điều kiện `!targetUrl.StartsWith("//")` chặn hoàn toàn open-redirect, `Webpush.FcmOptions == null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. NOT-TOKEN-0155 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng scheme nguy hiểm `javascript:alert(1)` -> FcmOptions = null [NOT-TOKEN-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0155 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl dạng scheme nguy hiểm `javascript:alert(1)` -> FcmOptions = null [NOT-TOKEN-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl dạng scheme nguy hiểm `javascript:alert(1)` -> FcmOptions = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='javascript:alert(1)', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='javascript:alert(1)', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions == null`, không tạo link độc hại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. NOT-TOKEN-0156 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl thiếu dấu `/` đầu (`recipes/42`) -> FcmOptions = null [NOT-TOKEN-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0156 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl thiếu dấu `/` đầu (`recipes/42`) -> FcmOptions = null [NOT-TOKEN-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl thiếu dấu `/` đầu (`recipes/42`) -> FcmOptions = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='recipes/42', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='recipes/42', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions == null` do không bắt đầu bằng `'/'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. NOT-TOKEN-0157 — FCM Push Dispatcher & Transport — BuildMessages với danh sách rỗng 0 token -> trả danh sách rỗng [NOT-TOKEN-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0157 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages với danh sách rỗng 0 token -> trả danh sách rỗng [NOT-TOKEN-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages với danh sách rỗng 0 token -> trả danh sách rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: tokens=[]. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: tokens=[]. |
| 8 | **Kết quả mong đợi** | Trả về mảng rỗng `Count == 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. NOT-TOKEN-0158 — FCM Push Dispatcher & Transport — BuildMessages với 3 token tạo đúng 3 đối tượng Message theo đúng thứ tự token [NOT-TOKEN-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0158 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages với 3 token tạo đúng 3 đối tượng Message theo đúng thứ tự token [NOT-TOKEN-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages với 3 token tạo đúng 3 đối tượng Message theo đúng thứ tự token. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: tokens=['t1','t2','t3']. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: tokens=['t1','t2','t3']. |
| 8 | **Kết quả mong đợi** | Trả 3 `Message` có `Token` lần lượt `'t1'`, `'t2'`, `'t3'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. NOT-TOKEN-0159 — FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport chưa cấu hình CredentialsJson/CredentialsPath -> IsAvailable = false [NOT-TOKEN-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0159 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport chưa cấu hình CredentialsJson/CredentialsPath -> IsAvailable = false [NOT-TOKEN-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: FirebaseAdminMessagingTransport chưa cấu hình CredentialsJson/CredentialsPath -> IsAvailable = false. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: IConfiguration không có khóa `Firebase:Credentials*`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: IConfiguration không có khóa `Firebase:Credentials*`. |
| 8 | **Kết quả mong đợi** | `IsAvailable == false`, gọi `SendMulticastAsync` trả `(InvalidTokens=[], 0, 0)` an toàn không ném lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. NOT-TOKEN-0160 — FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport trỏ tới đường dẫn CredentialsPath không tồn tại -> IsAvailable = false an toàn [NOT-TOKEN-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0160 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — FirebaseAdminMessagingTransport trỏ tới đường dẫn CredentialsPath không tồn tại -> IsAvailable = false an toàn [NOT-TOKEN-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: FirebaseAdminMessagingTransport trỏ tới đường dẫn CredentialsPath không tồn tại -> IsAvailable = false an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Firebase:CredentialsPath='Z:/missing/nonexistent-fcm.json'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Firebase:CredentialsPath='Z:/missing/nonexistent-fcm.json'. |
| 8 | **Kết quả mong đợi** | `IsAvailable == false`, ghi log warning và bỏ qua gửi push thay vì làm sập host. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. NOT-TOKEN-0161 — FCM Push Dispatcher & Transport — DispatchAsync khi danh sách notifications rỗng -> thoát sớm 0 truy vấn DB, 0 lượt gọi transport [NOT-TOKEN-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0161 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync khi danh sách notifications rỗng -> thoát sớm 0 truy vấn DB, 0 lượt gọi transport [NOT-TOKEN-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync khi danh sách notifications rỗng -> thoát sớm 0 truy vấn DB, 0 lượt gọi transport. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: notifications=[], transport.IsAvailable=true. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: notifications=[], transport.IsAvailable=true. |
| 8 | **Kết quả mong đợi** | Không gọi `SendMulticastAsync` (`Batches.Count == 0`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. NOT-TOKEN-0162 — FCM Push Dispatcher & Transport — DispatchAsync khi transport.IsAvailable = false -> thoát sớm không chạm DB hay mạng [NOT-TOKEN-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0162 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync khi transport.IsAvailable = false -> thoát sớm không chạm DB hay mạng [NOT-TOKEN-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync khi transport.IsAvailable = false -> thoát sớm không chạm DB hay mạng. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: 1 notification cho User 7 (có 2 token), transport.IsAvailable=false. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: 1 notification cho User 7 (có 2 token), transport.IsAvailable=false. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 0`, token trong DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. NOT-TOKEN-0163 — FCM Push Dispatcher & Transport — DispatchAsync khi người nhận chưa đăng ký device token nào -> 0 lượt gọi transport [NOT-TOKEN-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0163 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync khi người nhận chưa đăng ký device token nào -> 0 lượt gọi transport [NOT-TOKEN-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync khi người nhận chưa đăng ký device token nào -> 0 lượt gọi transport. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Notification cho User 7, nhưng bảng `DeviceTokens` chỉ có token của User 8. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Notification cho User 7, nhưng bảng `DeviceTokens` chỉ có token của User 8. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 0`, không gửi nhầm sang token của User 8. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. NOT-TOKEN-0164 — FCM Push Dispatcher & Transport — DispatchAsync gửi đúng cho 1 token đã đăng ký của User 7 [NOT-TOKEN-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0164 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync gửi đúng cho 1 token đã đăng ký của User 7 [NOT-TOKEN-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync gửi đúng cho 1 token đã đăng ký của User 7. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 1 token `tok-1`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 1 token `tok-1`. |
| 8 | **Kết quả mong đợi** | Gọi `SendMulticastAsync` đúng 1 lần với `['tok-1']`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. NOT-TOKEN-0165 — FCM Push Dispatcher & Transport — DispatchAsync gửi cho User 7 có cả token WEB lẫn ANDROID trong cùng 1 batch [NOT-TOKEN-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0165 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync gửi cho User 7 có cả token WEB lẫn ANDROID trong cùng 1 batch [NOT-TOKEN-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync gửi cho User 7 có cả token WEB lẫn ANDROID trong cùng 1 batch. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có `tok-web` và `tok-android`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có `tok-web` và `tok-android`. |
| 8 | **Kết quả mong đợi** | Gọi `SendMulticastAsync` 1 batch chứa đủ 2 token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. NOT-TOKEN-0166 — FCM Push Dispatcher & Transport — DispatchAsync đúng biên batch tối đa 500 token -> chỉ chia thành 1 batch duy nhất [NOT-TOKEN-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0166 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync đúng biên batch tối đa 500 token -> chỉ chia thành 1 batch duy nhất [NOT-TOKEN-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync đúng biên batch tối đa 500 token -> chỉ chia thành 1 batch duy nhất. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có đúng 500 token (`tok-0`..`tok-499`). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có đúng 500 token (`tok-0`..`tok-499`). |
| 8 | **Kết quả mong đợi** | `Batches.Count == 1`, `Batches[0].Count == 500`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. NOT-TOKEN-0167 — FCM Push Dispatcher & Transport — DispatchAsync vượt biên 501 token -> tách chính xác thành 2 batch (500 + 1) [NOT-TOKEN-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0167 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync vượt biên 501 token -> tách chính xác thành 2 batch (500 + 1) [NOT-TOKEN-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync vượt biên 501 token -> tách chính xác thành 2 batch (500 + 1). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 501 token (`tok-0`..`tok-500`). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 501 token (`tok-0`..`tok-500`). |
| 8 | **Kết quả mong đợi** | `Batches.Count == 2`: batch đầu 500 token, batch sau 1 token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. NOT-TOKEN-0168 — FCM Push Dispatcher & Transport — DispatchAsync với 505 token -> tách thành 2 batch (500 + 5) [NOT-TOKEN-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0168 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync với 505 token -> tách thành 2 batch (500 + 5) [NOT-TOKEN-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync với 505 token -> tách thành 2 batch (500 + 5). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 505 token. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 505 token. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 2`: `500` và `5`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. NOT-TOKEN-0169 — FCM Push Dispatcher & Transport — DispatchAsync với 1000 token -> tách thành đúng 2 batch (500 + 500) [NOT-TOKEN-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0169 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync với 1000 token -> tách thành đúng 2 batch (500 + 500) [NOT-TOKEN-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync với 1000 token -> tách thành đúng 2 batch (500 + 500). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 1000 token. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 1000 token. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 2`: mỗi batch 500 token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. NOT-TOKEN-0170 — FCM Push Dispatcher & Transport — DispatchAsync với 1005 token -> tách thành 3 batch (500 + 500 + 5) [NOT-TOKEN-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0170 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync với 1005 token -> tách thành 3 batch (500 + 500 + 5) [NOT-TOKEN-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync với 1005 token -> tách thành 3 batch (500 + 500 + 5). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 1005 token. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 1005 token. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 3`: `500`, `500`, `5`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. NOT-TOKEN-0171 — FCM Push Dispatcher & Transport — DispatchAsync cho đợt broadcast 3 User (User 1 có 2 token, User 2 có 0 token, User 3 có 1 token) [NOT-TOKEN-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0171 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync cho đợt broadcast 3 User (User 1 có 2 token, User 2 có 0 token, User 3 có 1 token) [NOT-TOKEN-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync cho đợt broadcast 3 User (User 1 có 2 token, User 2 có 0 token, User 3 có 1 token). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Truyền 3 `NotificationRecord` của User 1, 2, 3 trong một lần `DispatchAsync`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Truyền 3 `NotificationRecord` của User 1, 2, 3 trong một lần `DispatchAsync`. |
| 8 | **Kết quả mong đợi** | Chỉ đọc DB 1 lần cho tập `[1,2,3]`; gọi transport 2 lần (cho User 1 với 2 token và User 3 với 1 token), bỏ qua User 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. NOT-TOKEN-0172 — FCM Push Dispatcher & Transport — Tự động xóa (prune) token bị FCM báo lỗi Unregistered khỏi DB [NOT-TOKEN-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0172 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Tự động xóa (prune) token bị FCM báo lỗi Unregistered khỏi DB [NOT-TOKEN-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Tự động xóa (prune) token bị FCM báo lỗi Unregistered khỏi DB. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có `tok-ok` và `tok-unreg`; transport báo `InvalidTokens=['tok-unreg']` (Unregistered). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có `tok-ok` và `tok-unreg`; transport báo `InvalidTokens=['tok-unreg']` (Unregistered). |
| 8 | **Kết quả mong đợi** | Sau `DispatchAsync`, `tok-unreg` bị xóa khỏi `NotificationDeviceTokens`, còn `tok-ok` được giữ lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. NOT-TOKEN-0173 — FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi InvalidArgument [NOT-TOKEN-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0173 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi InvalidArgument [NOT-TOKEN-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Tự động xóa token bị FCM báo lỗi InvalidArgument. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Transport trả `tok-bad-arg` trong `InvalidTokens` (do `MessagingErrorCode.InvalidArgument`). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Transport trả `tok-bad-arg` trong `InvalidTokens` (do `MessagingErrorCode.InvalidArgument`). |
| 8 | **Kết quả mong đợi** | Dòng `tok-bad-arg` bị dọn sạch khỏi bảng `NotificationDeviceTokens`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. NOT-TOKEN-0174 — FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi SenderIdMismatch [NOT-TOKEN-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0174 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Tự động xóa token bị FCM báo lỗi SenderIdMismatch [NOT-TOKEN-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Tự động xóa token bị FCM báo lỗi SenderIdMismatch. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Transport trả `tok-wrong-sender` trong `InvalidTokens` (do `MessagingErrorCode.SenderIdMismatch`). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Transport trả `tok-wrong-sender` trong `InvalidTokens` (do `MessagingErrorCode.SenderIdMismatch`). |
| 8 | **Kết quả mong đợi** | Dòng `tok-wrong-sender` bị xóa khỏi DB để các đợt gửi sau không tốn quota. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. NOT-TOKEN-0175 — FCM Push Dispatcher & Transport — KHÔNG xóa token khi FCM gặp lỗi tạm thời (Unavailable / Internal / QuotaExceeded) [NOT-TOKEN-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0175 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — KHÔNG xóa token khi FCM gặp lỗi tạm thời (Unavailable / Internal / QuotaExceeded) [NOT-TOKEN-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: KHÔNG xóa token khi FCM gặp lỗi tạm thời (Unavailable / Internal / QuotaExceeded). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Transport trả `FailureCount=1` nhưng `InvalidTokens=[]` (lỗi mạng/server FCM tạm thời). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Transport trả `FailureCount=1` nhưng `InvalidTokens=[]` (lỗi mạng/server FCM tạm thời). |
| 8 | **Kết quả mong đợi** | Tất cả token của User 7 vẫn được giữ nguyên trong `NotificationDeviceTokens` để nhận các thông báo sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. NOT-TOKEN-0176 — FCM Push Dispatcher & Transport — Dọn sạch token hỏng nằm rải rác ở cả batch 1 (500) và batch 2 (5) [NOT-TOKEN-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0176 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Dọn sạch token hỏng nằm rải rác ở cả batch 1 (500) và batch 2 (5) [NOT-TOKEN-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Dọn sạch token hỏng nằm rải rác ở cả batch 1 (500) và batch 2 (5). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 505 token; `tok-2` (batch 1) và `tok-501` (batch 2) bị đánh dấu invalid. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 505 token; `tok-2` (batch 1) và `tok-501` (batch 2) bị đánh dấu invalid. |
| 8 | **Kết quả mong đợi** | Tổng token còn lại trong DB đúng `503`; cả `tok-2` và `tok-501` đều đã bị xóa trong một lần `SaveChangesAsync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. NOT-TOKEN-0177 — FCM Push Dispatcher & Transport — Dedupe tập invalidTokens khi cùng một user nhận 2 thông báo liên tiếp trong 1 đợt trước khi xóa [NOT-TOKEN-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0177 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Dedupe tập invalidTokens khi cùng một user nhận 2 thông báo liên tiếp trong 1 đợt trước khi xóa [NOT-TOKEN-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Dedupe tập invalidTokens khi cùng một user nhận 2 thông báo liên tiếp trong 1 đợt trước khi xóa. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Truyền 2 thông báo cho User 7; cả hai lượt đều báo `tok-stale` invalid. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Truyền 2 thông báo cho User 7; cả hai lượt đều báo `tok-stale` invalid. |
| 8 | **Kết quả mong đợi** | `HashSet<string>` gom `tok-stale` và xóa an toàn 1 lần mà không lỗi `DbUpdateConcurrencyException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. NOT-TOKEN-0178 — FCM Push Dispatcher & Transport — Chịu lỗi: transport ném ngoại lệ HttpRequestException ở batch 1 không làm mất thông báo in-app và vẫn chạy tiếp batch 2 [NOT-TOKEN-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0178 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Chịu lỗi: transport ném ngoại lệ HttpRequestException ở batch 1 không làm mất thông báo in-app và vẫn chạy tiếp batch 2 [NOT-TOKEN-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Chịu lỗi: transport ném ngoại lệ HttpRequestException ở batch 1 không làm mất thông báo in-app và vẫn chạy tiếp batch 2. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 505 token; giả lập batch 1 ném `HttpRequestException`, batch 2 thành công. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 505 token; giả lập batch 1 ném `HttpRequestException`, batch 2 thành công. |
| 8 | **Kết quả mong đợi** | Ngoại lệ được catch và log error; bản ghi `NotificationRecord` trong SQL vẫn còn nguyên và batch 2 (5 token) vẫn được gửi! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. NOT-TOKEN-0179 — FCM Push Dispatcher & Transport — Tôn trọng hủy tác vụ: OperationCanceledException từ CancellationToken không bị nuốt [NOT-TOKEN-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0179 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — Tôn trọng hủy tác vụ: OperationCanceledException từ CancellationToken không bị nuốt [NOT-TOKEN-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: Tôn trọng hủy tác vụ: OperationCanceledException từ CancellationToken không bị nuốt. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Truyền `CancellationToken` đã cancel vào `DispatchAsync` khi gửi multicast. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Truyền `CancellationToken` đã cancel vào `DispatchAsync` khi gửi multicast. |
| 8 | **Kết quả mong đợi** | `when (ex is not OperationCanceledException)` cho phép `OperationCanceledException` nổi lên đúng chuẩn hủy tiến trình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. NOT-TOKEN-0180 — FCM Push Dispatcher & Transport — PersistAndPushAsync đảm bảo thứ tự: Lưu SQL trước -> bắn SignalR -> bắn Firebase FCM [NOT-TOKEN-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0180 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — PersistAndPushAsync đảm bảo thứ tự: Lưu SQL trước -> bắn SignalR -> bắn Firebase FCM [NOT-TOKEN-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: PersistAndPushAsync đảm bảo thứ tự: Lưu SQL trước -> bắn SignalR -> bắn Firebase FCM. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Gọi `PersistAndPushAsync` với 1 thông báo mới cho User 7. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Gọi `PersistAndPushAsync` với 1 thông báo mới cho User 7. |
| 8 | **Kết quả mong đợi** | Khi spy SignalR và spy FCM nhận được thông báo, `NotificationId` tự tăng từ SQL đã khác 0 và dòng dữ liệu đã commit trong DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 181. NOT-TOKEN-0181 — FCM Push Dispatcher & Transport — InitializeMessaging: CredentialsJson sai cấu trúc JSON hoặc thiếu trường ServiceAccount -> catch lỗi và hạ IsAvailable = false an toàn [NOT-TOKEN-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0181 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — InitializeMessaging: CredentialsJson sai cấu trúc JSON hoặc thiếu trường ServiceAccount -> catch lỗi và hạ IsAvailable = false an toàn [NOT-TOKEN-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: InitializeMessaging: CredentialsJson sai cấu trúc JSON hoặc thiếu trường ServiceAccount -> catch lỗi và hạ IsAvailable = false an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Firebase:CredentialsJson='{"broken":true}'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Firebase:CredentialsJson='{"broken":true}'. |
| 8 | **Kết quả mong đợi** | Không làm crash startup ứng dụng; ghi `LogError` và đặt `IsAvailable == false` để dịch vụ tiếp tục chạy in-app/SignalR. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 182. NOT-TOKEN-0182 — FCM Push Dispatcher & Transport — InitializeMessaging: cả CredentialsJson và CredentialsPath đều là khoảng trắng -> ghi LogInformation và tắt push [NOT-TOKEN-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0182 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — InitializeMessaging: cả CredentialsJson và CredentialsPath đều là khoảng trắng -> ghi LogInformation và tắt push [NOT-TOKEN-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: InitializeMessaging: cả CredentialsJson và CredentialsPath đều là khoảng trắng -> ghi LogInformation và tắt push. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: CredentialsJson='   ', CredentialsPath='   '. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: CredentialsJson='   ', CredentialsPath='   '. |
| 8 | **Kết quả mong đợi** | `IsAvailable == false`, ghi log `'Firebase FCM credentials are not configured; push delivery is disabled.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 183. NOT-TOKEN-0183 — FCM Push Dispatcher & Transport — InitializeMessaging: ưu tiên đọc CredentialsJson khi cả CredentialsJson và CredentialsPath cùng được khai báo [NOT-TOKEN-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0183 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — InitializeMessaging: ưu tiên đọc CredentialsJson khi cả CredentialsJson và CredentialsPath cùng được khai báo [NOT-TOKEN-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: InitializeMessaging: ưu tiên đọc CredentialsJson khi cả CredentialsJson và CredentialsPath cùng được khai báo. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Khai báo đồng thời `CredentialsJson` và `CredentialsPath`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Khai báo đồng thời `CredentialsJson` và `CredentialsPath`. |
| 8 | **Kết quả mong đợi** | Nhánh `if (!string.IsNullOrWhiteSpace(credentialsJson))` được ưu tiên đánh giá trước `File.Exists(credentialsPath)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 184. NOT-TOKEN-0184 — FCM Push Dispatcher & Transport — InitializeMessaging: tái sử dụng instance `FirebaseApp.GetInstance('JamesThewNotificationFcm')` đã khởi tạo sẵn [NOT-TOKEN-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0184 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — InitializeMessaging: tái sử dụng instance `FirebaseApp.GetInstance('JamesThewNotificationFcm')` đã khởi tạo sẵn [NOT-TOKEN-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: InitializeMessaging: tái sử dụng instance `FirebaseApp.GetInstance('JamesThewNotificationFcm')` đã khởi tạo sẵn. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Đã có `FirebaseApp` tên `'JamesThewNotificationFcm'` trong AppDomain. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Đã có `FirebaseApp` tên `'JamesThewNotificationFcm'` trong AppDomain. |
| 8 | **Kết quả mong đợi** | Trả về ngay `FirebaseMessaging.GetMessaging(existingApp)` mà không gọi `FirebaseApp.Create` trùng tên gây lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 185. NOT-TOKEN-0185 — FCM Push Dispatcher & Transport — InitializeMessaging: cơ chế `Lazy<FirebaseMessaging?>` chỉ khởi tạo SDK đúng 1 lần khi kiểm tra `IsAvailable` hoặc gửi tin lần đầu [NOT-TOKEN-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0185 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — InitializeMessaging: cơ chế `Lazy<FirebaseMessaging?>` chỉ khởi tạo SDK đúng 1 lần khi kiểm tra `IsAvailable` hoặc gửi tin lần đầu [NOT-TOKEN-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: InitializeMessaging: cơ chế `Lazy<FirebaseMessaging?>` chỉ khởi tạo SDK đúng 1 lần khi kiểm tra `IsAvailable` hoặc gửi tin lần đầu. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Gọi `transport.IsAvailable` 10 lần liên tiếp từ nhiều luồng. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Gọi `transport.IsAvailable` 10 lần liên tiếp từ nhiều luồng. |
| 8 | **Kết quả mong đợi** | Hàm `InitializeMessaging` chỉ chạy đúng 1 lần duy nhất (thread-safe). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 186. NOT-TOKEN-0186 — FCM Push Dispatcher & Transport — FirebasePushDispatcher.IsConfigured phản chiếu trực tiếp `transport.IsAvailable` [NOT-TOKEN-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0186 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — FirebasePushDispatcher.IsConfigured phản chiếu trực tiếp `transport.IsAvailable` [NOT-TOKEN-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: FirebasePushDispatcher.IsConfigured phản chiếu trực tiếp `transport.IsAvailable`. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Thử 2 stub transport với `IsAvailable=true` và `IsAvailable=false`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Thử 2 stub transport với `IsAvailable=true` và `IsAvailable=false`. |
| 8 | **Kết quả mong đợi** | `dispatcher.IsConfigured` trả `true` và `false` tương ứng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 187. NOT-TOKEN-0187 — FCM Push Dispatcher & Transport — DispatchAsync khử trùng token (`.Distinct()`) trên cùng một UserId trước khi chia lô gửi [NOT-TOKEN-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0187 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync khử trùng token (`.Distinct()`) trên cùng một UserId trước khi chia lô gửi [NOT-TOKEN-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync khử trùng token (`.Distinct()`) trên cùng một UserId trước khi chia lô gửi. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Giả lập kết quả đọc token của User 7 có 2 chuỗi trùng `'tok-dup'` (trên InMemory DB không enforce unique index). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Giả lập kết quả đọc token của User 7 có 2 chuỗi trùng `'tok-dup'` (trên InMemory DB không enforce unique index). |
| 8 | **Kết quả mong đợi** | `tokensByUser[7].Distinct()` loại bỏ bản trùng, chỉ gửi đúng 1 tin tới `'tok-dup'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 188. NOT-TOKEN-0188 — FCM Push Dispatcher & Transport — DispatchAsync so khớp chuỗi invalidTokens phân biệt chữ hoa/thường (`StringComparer.Ordinal`) [NOT-TOKEN-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0188 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync so khớp chuỗi invalidTokens phân biệt chữ hoa/thường (`StringComparer.Ordinal`) [NOT-TOKEN-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync so khớp chuỗi invalidTokens phân biệt chữ hoa/thường (`StringComparer.Ordinal`). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có `'Tok-ABC'` và `'tok-abc'`; transport chỉ báo `'tok-abc'` hỏng. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có `'Tok-ABC'` và `'tok-abc'`; transport chỉ báo `'tok-abc'` hỏng. |
| 8 | **Kết quả mong đợi** | `HashSet<string>(StringComparer.Ordinal)` chỉ xóa đúng `'tok-abc'`, giữ nguyên `'Tok-ABC'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 189. NOT-TOKEN-0189 — FCM Push Dispatcher & Transport — RemoveInvalidTokensAsync khi token hỏng vừa bị người dùng chủ động Logout xóa trước đó (`staleRecords.Count == 0`) [NOT-TOKEN-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0189 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — RemoveInvalidTokensAsync khi token hỏng vừa bị người dùng chủ động Logout xóa trước đó (`staleRecords.Count == 0`) [NOT-TOKEN-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: RemoveInvalidTokensAsync khi token hỏng vừa bị người dùng chủ động Logout xóa trước đó (`staleRecords.Count == 0`). |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Transport báo `'tok-gone'` invalid, nhưng User vừa gọi `DELETE /device-tokens` xóa `'tok-gone'` xong. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Transport báo `'tok-gone'` invalid, nhưng User vừa gọi `DELETE /device-tokens` xóa `'tok-gone'` xong. |
| 8 | **Kết quả mong đợi** | `if (staleRecords.Count == 0) return;` thoát êm ái, không gọi `SaveChangesAsync` rỗng hay ném lỗi concurrency. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 190. NOT-TOKEN-0190 — FCM Push Dispatcher & Transport — DispatchAsync dọn token hỏng đồng thời của nhiều User khác nhau trong cùng một đợt broadcast [NOT-TOKEN-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0190 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync dọn token hỏng đồng thời của nhiều User khác nhau trong cùng một đợt broadcast [NOT-TOKEN-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync dọn token hỏng đồng thời của nhiều User khác nhau trong cùng một đợt broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Broadcast cho User 1 (`tok-1-bad`, `tok-1-ok`) và User 2 (`tok-2-bad`, `tok-2-ok`). 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Broadcast cho User 1 (`tok-1-bad`, `tok-1-ok`) và User 2 (`tok-2-bad`, `tok-2-ok`). |
| 8 | **Kết quả mong đợi** | Sau 1 lần `DispatchAsync`, cả `tok-1-bad` và `tok-2-bad` bị xóa sạch; `tok-1-ok` và `tok-2-ok` giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 191. NOT-TOKEN-0191 — FCM Push Dispatcher & Transport — DispatchAsync dùng `IServiceScopeFactory.CreateAsyncScope()` riêng để không xung đột với `NotificationDbContext` của caller [NOT-TOKEN-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0191 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync dùng `IServiceScopeFactory.CreateAsyncScope()` riêng để không xung đột với `NotificationDbContext` của caller [NOT-TOKEN-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync dùng `IServiceScopeFactory.CreateAsyncScope()` riêng để không xung đột với `NotificationDbContext` của caller. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Gọi `PersistAndPushAsync` từ một request scope đang mở transaction/tracking. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Gọi `PersistAndPushAsync` từ một request scope đang mở transaction/tracking. |
| 8 | **Kết quả mong đợi** | `DispatchAsync` mở scope riêng đọc `AsNoTracking()` và xóa stale token an toàn mà không làm bẩn ChangeTracker bên ngoài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 192. NOT-TOKEN-0192 — FCM Push Dispatcher & Transport — SendMulticastAsync trên transport thật trả kết quả rỗng `(0, 0)` ngay khi danh sách `tokens` truyền vào có `Count == 0` [NOT-TOKEN-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0192 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — SendMulticastAsync trên transport thật trả kết quả rỗng `(0, 0)` ngay khi danh sách `tokens` truyền vào có `Count == 0` [NOT-TOKEN-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: SendMulticastAsync trên transport thật trả kết quả rỗng `(0, 0)` ngay khi danh sách `tokens` truyền vào có `Count == 0`. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Gọi `SendMulticastAsync(notification, [], ct)`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Gọi `SendMulticastAsync(notification, [], ct)`. |
| 8 | **Kết quả mong đợi** | Trả `new FirebaseMulticastAttemptResult([], 0, 0)` không gọi mạng tới Google FCM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 193. NOT-TOKEN-0193 — FCM Push Dispatcher & Transport — PersistAndPushAsync với danh sách rỗng `[]` thoát ngay ở dòng đầu không gọi `SaveChangesAsync`, SignalR hay FCM [NOT-TOKEN-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0193 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — PersistAndPushAsync với danh sách rỗng `[]` thoát ngay ở dòng đầu không gọi `SaveChangesAsync`, SignalR hay FCM [NOT-TOKEN-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: PersistAndPushAsync với danh sách rỗng `[]` thoát ngay ở dòng đầu không gọi `SaveChangesAsync`, SignalR hay FCM. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Gọi `PersistAndPushAsync([], ct)`. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Gọi `PersistAndPushAsync([], ct)`. |
| 8 | **Kết quả mong đợi** | 0 lệnh SQL, 0 tin SignalR, 0 lượt gọi `pushDispatcher.DispatchAsync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 194. NOT-TOKEN-0194 — FCM Push Dispatcher & Transport — PersistAndPushAsync khi `pushDispatcher == null` vẫn lưu SQL và bắn SignalR cho tất cả người nhận bình thường [NOT-TOKEN-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0194 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — PersistAndPushAsync khi `pushDispatcher == null` vẫn lưu SQL và bắn SignalR cho tất cả người nhận bình thường [NOT-TOKEN-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: PersistAndPushAsync khi `pushDispatcher == null` vẫn lưu SQL và bắn SignalR cho tất cả người nhận bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Khởi tạo `NotificationApplicationService` với `pushDispatcher: null`; truyền 2 thông báo. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Khởi tạo `NotificationApplicationService` với `pushDispatcher: null`; truyền 2 thông báo. |
| 8 | **Kết quả mong đợi** | 2 dòng lưu vào `Notifications` và 2 sự kiện `notificationReceived` bắn qua SignalR thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 195. NOT-TOKEN-0195 — FCM Push Dispatcher & Transport — BuildMessages giữ nguyên ký tự tiếng Việt Unicode và emoji trong cả Notification.Title/Body lẫn từ điển Data [NOT-TOKEN-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0195 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages giữ nguyên ký tự tiếng Việt Unicode và emoji trong cả Notification.Title/Body lẫn từ điển Data [NOT-TOKEN-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages giữ nguyên ký tự tiếng Việt Unicode và emoji trong cả Notification.Title/Body lẫn từ điển Data. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: Title='Món mới 🍲', Message='Bò sốt vang kiểu Pháp'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: Title='Món mới 🍲', Message='Bò sốt vang kiểu Pháp'. |
| 8 | **Kết quả mong đợi** | Cả `Notification`, `Android.Notification` và `Data` đều mang nguyên vẹn chuỗi UTF-8. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 196. NOT-TOKEN-0196 — FCM Push Dispatcher & Transport — BuildMessages với `NotificationId = 0` (chưa lưu) và `NotificationId = 12345` (đã lưu) chuyển đổi sang chuỗi số chính xác [NOT-TOKEN-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0196 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — BuildMessages với `NotificationId = 0` (chưa lưu) và `NotificationId = 12345` (đã lưu) chuyển đổi sang chuỗi số chính xác [NOT-TOKEN-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: BuildMessages với `NotificationId = 0` (chưa lưu) và `NotificationId = 12345` (đã lưu) chuyển đổi sang chuỗi số chính xác. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: NotificationId=12345. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: NotificationId=12345. |
| 8 | **Kết quả mong đợi** | `Data['notificationId'] == '12345'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 197. NOT-TOKEN-0197 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl có dấu gạch chéo cuối `'https://jamesthew.example.com/'` ghép với `'/recipes/42'` không sinh hai dấu `//` thừa [NOT-TOKEN-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0197 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl có dấu gạch chéo cuối `'https://jamesthew.example.com/'` ghép với `'/recipes/42'` không sinh hai dấu `//` thừa [NOT-TOKEN-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: LinkBaseUrl có dấu gạch chéo cuối `'https://jamesthew.example.com/'` ghép với `'/recipes/42'` không sinh hai dấu `//` thừa. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com/'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42', webLinkBaseUrl='https://jamesthew.example.com/'. |
| 8 | **Kết quả mong đợi** | `new Uri(baseUri, targetUrl)` chuẩn hóa thành `'https://jamesthew.example.com/recipes/42'` chuẩn RFC. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 198. NOT-TOKEN-0198 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl bị cấu hình sai cú pháp URL `'not a url'` -> trả null an toàn không ném UriFormatException [NOT-TOKEN-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0198 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: LinkBaseUrl bị cấu hình sai cú pháp URL `'not a url'` -> trả null an toàn không ném UriFormatException [NOT-TOKEN-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: LinkBaseUrl bị cấu hình sai cú pháp URL `'not a url'` -> trả null an toàn không ném UriFormatException. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42', webLinkBaseUrl='not a url'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42', webLinkBaseUrl='not a url'. |
| 8 | **Kết quả mong đợi** | `Uri.TryCreate` trả `false` -> `Webpush.FcmOptions == null` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 199. NOT-TOKEN-0199 — FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl có query và hash fragment `'/recipes/42?lang=vi#steps'` ghép với HTTPS base URL giữ đủ query/fragment [NOT-TOKEN-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0199 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — ResolveHttpsWebLink: TargetUrl có query và hash fragment `'/recipes/42?lang=vi#steps'` ghép với HTTPS base URL giữ đủ query/fragment [NOT-TOKEN-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: ResolveHttpsWebLink: TargetUrl có query và hash fragment `'/recipes/42?lang=vi#steps'` ghép với HTTPS base URL giữ đủ query/fragment. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: TargetUrl='/recipes/42?lang=vi#steps', webLinkBaseUrl='https://jamesthew.example.com'. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: TargetUrl='/recipes/42?lang=vi#steps', webLinkBaseUrl='https://jamesthew.example.com'. |
| 8 | **Kết quả mong đợi** | `Webpush.FcmOptions.Link == 'https://jamesthew.example.com/recipes/42?lang=vi#steps'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 200. NOT-TOKEN-0200 — FCM Push Dispatcher & Transport — DispatchAsync với 1500 thiết bị trên 1 tài khoản thử nghiệm tải cao -> chia chính xác thành 3 batch 500 + 500 + 500 [NOT-TOKEN-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | NOT-TOKEN-0200 |
| 3 | **Tên kiểm thử** | FCM Push Dispatcher & Transport — DispatchAsync với 1500 thiết bị trên 1 tài khoản thử nghiệm tải cao -> chia chính xác thành 3 batch 500 + 500 + 500 [NOT-TOKEN-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic đóng gói FCM payload, chia lô 500 token và dọn token hỏng: DispatchAsync với 1500 thiết bị trên 1 tài khoản thử nghiệm tải cao -> chia chính xác thành 3 batch 500 + 500 + 500. |
| 5 | **Môi trường kiểm thử** | Môi trường Unit/Integration QA cô lập cho FirebasePushDispatcher và FirebaseAdminMessagingTransport; NotificationDbContext riêng, RecordingFirebaseTransport giả lập phản hồi SendEachAsync (Success/MessagingErrorCode) và IConfiguration in-memory; không kết nối Google FCM thật, không chứa ServiceAccount private key thật. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo fixture NotificationDbContext và cấu hình/transport test: User 7 có 1500 device tokens. 2) Gọi trực tiếp `FirebaseAdminMessagingTransport.BuildMessages` hoặc `FirebasePushDispatcher.DispatchAsync` / `PersistAndPushAsync`. 3) Thu thập danh sách `Message` hoặc các lô `Batches` mà `IFirebaseMessagingTransport` ghi nhận. 4) Truy vấn lại bảng `NotificationDeviceTokens` và `Notifications` để kiểm chứng trạng thái lưu trữ và số token bị dọn. 5) Lưu log kiểm thử không chứa khóa bí mật dịch vụ thật. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập dữ liệu: User 7 có 1500 device tokens. |
| 8 | **Kết quả mong đợi** | `Batches.Count == 3`, mỗi batch đúng 500 token theo hằng số `MaxMulticastBatchSize = 500`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: FirebasePushDispatcher.DispatchAsync/RemoveInvalidTokensAsync; FirebaseAdminMessagingTransport.BuildMessages/ResolveHttpsWebLink. Thiết kế test case chi tiết; chưa chạy thực tế. |
