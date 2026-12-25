# E2E-AUTH — Hành trình đăng ký gói Monthly/Yearly, Billing/Payment Checkout Saga & đồng bộ Outbox `subscription.activated`

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `RegisterPage`/`ProfilePage` -> YARP Gateway (`:8000`) -> `AuthService.RegisterWithBillingAsync` (`backend:5000`) -> `billing-service:5002` -> `payment-service:5005` -> RabbitMQ `jamesthew.events` -> `CatalogSyncConsumerWorker` & `NotificationEventProcessor`
- **Mã nguồn đối chiếu:** `frontend/src/pages/auth/RegisterPage.jsx`, `backend/Services/AuthService.cs`, `services/billing/*`, `services/payment/*`, `services/catalog/Messaging/CatalogSyncConsumerWorker.cs`, `services/notification/Services/NotificationEventProcessor.cs`
- **Fixture & Topo kiểm thử:** Gói `MONTHLY` ($10 / 30d) & `YEARLY` ($100 / 365d), chia doanh thu 10% Admin / 90% Chef, bù trừ xóa User khi lỗi 4xx vs giữ Pending khi Billing 5xx/timeout, PCI-DSS `CardLast4`, gia hạn `Idempotency-Key`.
- **Tổng số test case:** **100** (`Critical`: 80 · `Major`: 20 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-AUTH-0001` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0001] | Critical | Untested |
| 2 | `E2E-AUTH-0002` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0002] | Critical | Untested |
| 3 | `E2E-AUTH-0003` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0003] | Critical | Untested |
| 4 | `E2E-AUTH-0004` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0004] | Critical | Untested |
| 5 | `E2E-AUTH-0005` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0005] | Critical | Untested |
| 6 | `E2E-AUTH-0006` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0006] | Critical | Untested |
| 7 | `E2E-AUTH-0007` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0007] | Critical | Untested |
| 8 | `E2E-AUTH-0008` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0008] | Critical | Untested |
| 9 | `E2E-AUTH-0009` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0009] | Critical | Untested |
| 10 | `E2E-AUTH-0010` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0010] | Critical | Untested |
| 11 | `E2E-AUTH-0011` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0011] | Critical | Untested |
| 12 | `E2E-AUTH-0012` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0012] | Critical | Untested |
| 13 | `E2E-AUTH-0013` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0013] | Critical | Untested |
| 14 | `E2E-AUTH-0014` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0014] | Critical | Untested |
| 15 | `E2E-AUTH-0015` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0015] | Critical | Untested |
| 16 | `E2E-AUTH-0016` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0016] | Major | Untested |
| 17 | `E2E-AUTH-0017` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0017] | Major | Untested |
| 18 | `E2E-AUTH-0018` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0018] | Major | Untested |
| 19 | `E2E-AUTH-0019` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0019] | Major | Untested |
| 20 | `E2E-AUTH-0020` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0020] | Major | Untested |
| 21 | `E2E-AUTH-0021` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0021] | Critical | Untested |
| 22 | `E2E-AUTH-0022` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0022] | Critical | Untested |
| 23 | `E2E-AUTH-0023` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0023] | Critical | Untested |
| 24 | `E2E-AUTH-0024` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0024] | Critical | Untested |
| 25 | `E2E-AUTH-0025` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0025] | Critical | Untested |
| 26 | `E2E-AUTH-0026` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0026] | Critical | Untested |
| 27 | `E2E-AUTH-0027` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0027] | Critical | Untested |
| 28 | `E2E-AUTH-0028` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0028] | Critical | Untested |
| 29 | `E2E-AUTH-0029` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0029] | Critical | Untested |
| 30 | `E2E-AUTH-0030` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0030] | Critical | Untested |
| 31 | `E2E-AUTH-0031` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0031] | Critical | Untested |
| 32 | `E2E-AUTH-0032` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0032] | Critical | Untested |
| 33 | `E2E-AUTH-0033` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0033] | Critical | Untested |
| 34 | `E2E-AUTH-0034` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0034] | Critical | Untested |
| 35 | `E2E-AUTH-0035` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0035] | Critical | Untested |
| 36 | `E2E-AUTH-0036` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0036] | Critical | Untested |
| 37 | `E2E-AUTH-0037` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0037] | Critical | Untested |
| 38 | `E2E-AUTH-0038` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0038] | Critical | Untested |
| 39 | `E2E-AUTH-0039` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0039] | Critical | Untested |
| 40 | `E2E-AUTH-0040` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0040] | Critical | Untested |
| 41 | `E2E-AUTH-0041` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0041] | Critical | Untested |
| 42 | `E2E-AUTH-0042` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0042] | Critical | Untested |
| 43 | `E2E-AUTH-0043` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0043] | Critical | Untested |
| 44 | `E2E-AUTH-0044` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0044] | Critical | Untested |
| 45 | `E2E-AUTH-0045` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0045] | Critical | Untested |
| 46 | `E2E-AUTH-0046` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0046] | Critical | Untested |
| 47 | `E2E-AUTH-0047` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0047] | Critical | Untested |
| 48 | `E2E-AUTH-0048` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0048] | Critical | Untested |
| 49 | `E2E-AUTH-0049` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0049] | Critical | Untested |
| 50 | `E2E-AUTH-0050` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0050] | Critical | Untested |
| 51 | `E2E-AUTH-0051` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0051] | Critical | Untested |
| 52 | `E2E-AUTH-0052` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0052] | Critical | Untested |
| 53 | `E2E-AUTH-0053` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0053] | Critical | Untested |
| 54 | `E2E-AUTH-0054` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0054] | Critical | Untested |
| 55 | `E2E-AUTH-0055` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0055] | Critical | Untested |
| 56 | `E2E-AUTH-0056` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0056] | Critical | Untested |
| 57 | `E2E-AUTH-0057` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0057] | Critical | Untested |
| 58 | `E2E-AUTH-0058` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0058] | Critical | Untested |
| 59 | `E2E-AUTH-0059` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0059] | Critical | Untested |
| 60 | `E2E-AUTH-0060` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0060] | Critical | Untested |
| 61 | `E2E-AUTH-0061` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0061] | Critical | Untested |
| 62 | `E2E-AUTH-0062` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0062] | Critical | Untested |
| 63 | `E2E-AUTH-0063` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0063] | Critical | Untested |
| 64 | `E2E-AUTH-0064` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0064] | Critical | Untested |
| 65 | `E2E-AUTH-0065` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0065] | Critical | Untested |
| 66 | `E2E-AUTH-0066` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0066] | Critical | Untested |
| 67 | `E2E-AUTH-0067` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0067] | Critical | Untested |
| 68 | `E2E-AUTH-0068` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0068] | Critical | Untested |
| 69 | `E2E-AUTH-0069` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0069] | Critical | Untested |
| 70 | `E2E-AUTH-0070` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0070] | Critical | Untested |
| 71 | `E2E-AUTH-0071` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0071] | Critical | Untested |
| 72 | `E2E-AUTH-0072` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0072] | Critical | Untested |
| 73 | `E2E-AUTH-0073` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0073] | Critical | Untested |
| 74 | `E2E-AUTH-0074` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0074] | Critical | Untested |
| 75 | `E2E-AUTH-0075` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0075] | Critical | Untested |
| 76 | `E2E-AUTH-0076` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0076] | Major | Untested |
| 77 | `E2E-AUTH-0077` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0077] | Major | Untested |
| 78 | `E2E-AUTH-0078` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0078] | Major | Untested |
| 79 | `E2E-AUTH-0079` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0079] | Major | Untested |
| 80 | `E2E-AUTH-0080` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0080] | Major | Untested |
| 81 | `E2E-AUTH-0081` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0081] | Major | Untested |
| 82 | `E2E-AUTH-0082` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0082] | Major | Untested |
| 83 | `E2E-AUTH-0083` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0083] | Major | Untested |
| 84 | `E2E-AUTH-0084` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0084] | Major | Untested |
| 85 | `E2E-AUTH-0085` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0085] | Major | Untested |
| 86 | `E2E-AUTH-0086` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0086] | Critical | Untested |
| 87 | `E2E-AUTH-0087` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0087] | Critical | Untested |
| 88 | `E2E-AUTH-0088` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0088] | Critical | Untested |
| 89 | `E2E-AUTH-0089` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0089] | Critical | Untested |
| 90 | `E2E-AUTH-0090` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0090] | Critical | Untested |
| 91 | `E2E-AUTH-0091` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0091] | Critical | Untested |
| 92 | `E2E-AUTH-0092` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0092] | Critical | Untested |
| 93 | `E2E-AUTH-0093` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0093] | Critical | Untested |
| 94 | `E2E-AUTH-0094` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0094] | Critical | Untested |
| 95 | `E2E-AUTH-0095` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0095] | Critical | Untested |
| 96 | `E2E-AUTH-0096` | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0096] | Major | Untested |
| 97 | `E2E-AUTH-0097` | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0097] | Major | Untested |
| 98 | `E2E-AUTH-0098` | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0098] | Major | Untested |
| 99 | `E2E-AUTH-0099` | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0099] | Major | Untested |
| 100 | `E2E-AUTH-0100` | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-AUTH-0001 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0001 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ (planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | HTTP 201 Created; User tạo trong JamesThewDb (Role=MEMBER); Subscription Active (+30 ngày) trong JamesThewBillingDb; PaymentRecord trong JamesThewPaymentDb chỉ lưu CardLast4='9010' + chia Admin=1.00m (10%) / Chef=9.00m (90%); cookie HttpOnly refreshToken được set; Outbox phát subscription.activated đồng bộ sang Catalog & Notification. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 2. E2E-AUTH-0002 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0002 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ (planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | Trên luồng 'Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ': khi đi đúng hợp đồng xác thực thì đạt kết quả (HTTP 201 Created; User tạo trong JamesThewDb (Role=MEMBER); Subscription Active (+30 ngày) trong JamesThewBillingDb; PaymentRecord trong JamesThewPaymentDb chỉ lưu CardLast4='9010' + chia Admin=1.00m (10%) / Chef=9.00m (90%); cookie HttpOnly refreshToken được set; Outbox phát subscription.activated đồng bộ sang Catalog & Notification.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 3. E2E-AUTH-0003 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0003 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ (planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ' vẫn hoàn tất đúng thiết kế không văng 500: HTTP 201 Created; User tạo trong JamesThewDb (Role=MEMBER); Subscription Active (+30 ngày) trong JamesThewBillingDb; PaymentRecord trong JamesThewPaymentDb chỉ lưu CardLast4='9010' + chia Admin=1.00m (10%) / Chef=9.00m (90%); cookie HttpOnly refreshToken được set; Outbox phát subscription.activated đồng bộ sang Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 4. E2E-AUTH-0004 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0004 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ (planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | Khi 'Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: HTTP 201 Created; User tạo trong JamesThewDb (Role=MEMBER); Subscription Active (+30 ngày) trong JamesThewBillingDb; PaymentRecord trong JamesThewPaymentDb chỉ lưu CardLast4='9010' + chia Admin=1.00m (10%) / Chef=9.00m (90%); cookie HttpOnly refreshToken được set; Outbox phát subscription.activated đồng bộ sang Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 5. E2E-AUTH-0005 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0005 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ [E2E-AUTH-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Đăng ký gói MONTHLY ($10 / 30 ngày) thành công xuyên suốt UI -> Gateway -> Identity -> Billing -> Payment -> RabbitMQ (planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); planType='MONTHLY', amount=10.00m, card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: HTTP 201 Created; User tạo trong JamesThewDb (Role=MEMBER); Subscription Active (+30 ngày) trong JamesThewBillingDb; PaymentRecord trong JamesThewPaymentDb chỉ lưu CardLast4='9010' + chia Admin=1.00m (10%) / Chef=9.00m (90%); cookie HttpOnly refreshToken được set; Outbox phát subscription.activated đồng bộ sang Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 6. E2E-AUTH-0006 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0006 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service (planType='YEARLY', amount=100.00m, card=4000123456789010) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); planType='YEARLY', amount=100.00m, card=4000123456789010 |
| 8 | **Kết quả mong đợi** | HTTP 201 Created; hạn gói +365 ngày; PaymentRecord chia Admin=10.00m / Chef=90.00m; CatalogDbContext.UserEntitlements và NotificationDbContext.Recipients cập nhật IsActive=true. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 7. E2E-AUTH-0007 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0007 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service (planType='YEARLY', amount=100.00m, card=4000123456789010) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); planType='YEARLY', amount=100.00m, card=4000123456789010 |
| 8 | **Kết quả mong đợi** | Trên luồng 'Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service': khi đi đúng hợp đồng xác thực thì đạt kết quả (HTTP 201 Created; hạn gói +365 ngày; PaymentRecord chia Admin=10.00m / Chef=90.00m; CatalogDbContext.UserEntitlements và NotificationDbContext.Recipients cập nhật IsActive=true.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 8. E2E-AUTH-0008 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0008 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service (planType='YEARLY', amount=100.00m, card=4000123456789010) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); planType='YEARLY', amount=100.00m, card=4000123456789010 |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service' vẫn hoàn tất đúng thiết kế không văng 500: HTTP 201 Created; hạn gói +365 ngày; PaymentRecord chia Admin=10.00m / Chef=90.00m; CatalogDbContext.UserEntitlements và NotificationDbContext.Recipients cập nhật IsActive=true. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 9. E2E-AUTH-0009 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0009 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service (planType='YEARLY', amount=100.00m, card=4000123456789010) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); planType='YEARLY', amount=100.00m, card=4000123456789010 |
| 8 | **Kết quả mong đợi** | Khi 'Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: HTTP 201 Created; hạn gói +365 ngày; PaymentRecord chia Admin=10.00m / Chef=90.00m; CatalogDbContext.UserEntitlements và NotificationDbContext.Recipients cập nhật IsActive=true. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 10. E2E-AUTH-0010 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0010 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service [E2E-AUTH-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Đăng ký gói YEARLY ($100 / 365 ngày) mặc định từ /register hoàn tất đồng bộ đa service (planType='YEARLY', amount=100.00m, card=4000123456789010) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); planType='YEARLY', amount=100.00m, card=4000123456789010 |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: HTTP 201 Created; hạn gói +365 ngày; PaymentRecord chia Admin=10.00m / Chef=90.00m; CatalogDbContext.UserEntitlements và NotificationDbContext.Recipients cập nhật IsActive=true. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 11. E2E-AUTH-0011 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0011 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) (location.state.from='/recipes/502'; đăng ký MONTHLY thành công) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); location.state.from='/recipes/502'; đăng ký MONTHLY thành công |
| 8 | **Kết quả mong đợi** | Trình duyệt tự quay về /recipes/502; request GET /api/recipes/502 đi kèm Bearer JWT mới; Catalog xác nhận Active (qua projection hoặc Billing fallback) và trả AccessLevel='FULL' 100% nguyên liệu/cách nấu. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 12. E2E-AUTH-0012 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0012 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) (location.state.from='/recipes/502'; đăng ký MONTHLY thành công) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); location.state.from='/recipes/502'; đăng ký MONTHLY thành công |
| 8 | **Kết quả mong đợi** | Trên luồng 'Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502)': khi đi đúng hợp đồng xác thực thì đạt kết quả (Trình duyệt tự quay về /recipes/502; request GET /api/recipes/502 đi kèm Bearer JWT mới; Catalog xác nhận Active (qua projection hoặc Billing fallback) và trả AccessLevel='FULL' 100% nguyên liệu/cách nấu.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 13. E2E-AUTH-0013 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0013 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) (location.state.from='/recipes/502'; đăng ký MONTHLY thành công) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); location.state.from='/recipes/502'; đăng ký MONTHLY thành công |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502)' vẫn hoàn tất đúng thiết kế không văng 500: Trình duyệt tự quay về /recipes/502; request GET /api/recipes/502 đi kèm Bearer JWT mới; Catalog xác nhận Active (qua projection hoặc Billing fallback) và trả AccessLevel='FULL' 100% nguyên liệu/cách nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 14. E2E-AUTH-0014 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0014 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) (location.state.from='/recipes/502'; đăng ký MONTHLY thành công) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); location.state.from='/recipes/502'; đăng ký MONTHLY thành công |
| 8 | **Kết quả mong đợi** | Khi 'Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Trình duyệt tự quay về /recipes/502; request GET /api/recipes/502 đi kèm Bearer JWT mới; Catalog xác nhận Active (qua projection hoặc Billing fallback) và trả AccessLevel='FULL' 100% nguyên liệu/cách nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 15. E2E-AUTH-0015 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0015 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) [E2E-AUTH-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Mở khóa tức thì công thức Paid ngay sau khi đăng ký từ trang xem trước (/recipes/502 -> /register -> returnTo /recipes/502) (location.state.from='/recipes/502'; đăng ký MONTHLY thành công) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); location.state.from='/recipes/502'; đăng ký MONTHLY thành công |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Trình duyệt tự quay về /recipes/502; request GET /api/recipes/502 đi kèm Bearer JWT mới; Catalog xác nhận Active (qua projection hoặc Billing fallback) và trả AccessLevel='FULL' 100% nguyên liệu/cách nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 16. E2E-AUTH-0016 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0016 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký (Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor |
| 8 | **Kết quả mong đợi** | NotificationDbContext lưu 1 bản ghi Welcome với eventKey 'subscription.activated:{userId}:{ticks}'; chuông Navbar hiển thị unreadCount=1; SMTP test sink nhận đúng 1 email kích hoạt. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 17. E2E-AUTH-0017 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0017 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký (Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor |
| 8 | **Kết quả mong đợi** | Trên luồng 'Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký': khi đi đúng hợp đồng xác thực thì đạt kết quả (NotificationDbContext lưu 1 bản ghi Welcome với eventKey 'subscription.activated:{userId}:{ticks}'; chuông Navbar hiển thị unreadCount=1; SMTP test sink nhận đúng 1 email kích hoạt.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 18. E2E-AUTH-0018 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0018 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký (Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký' vẫn hoàn tất đúng thiết kế không văng 500: NotificationDbContext lưu 1 bản ghi Welcome với eventKey 'subscription.activated:{userId}:{ticks}'; chuông Navbar hiển thị unreadCount=1; SMTP test sink nhận đúng 1 email kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 19. E2E-AUTH-0019 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0019 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký (Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor |
| 8 | **Kết quả mong đợi** | Khi 'Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: NotificationDbContext lưu 1 bản ghi Welcome với eventKey 'subscription.activated:{userId}:{ticks}'; chuông Navbar hiển thị unreadCount=1; SMTP test sink nhận đúng 1 email kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 20. E2E-AUTH-0020 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0020 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký [E2E-AUTH-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Hộp thư NotificationDropdown và Email chào mừng nhận thông báo 'Welcome to Chef James Thew VIP Pass!' sau đăng ký (Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Outbox subscription.activated -> jamesthew.notification.queue -> NotificationEventProcessor |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: NotificationDbContext lưu 1 bản ghi Welcome với eventKey 'subscription.activated:{userId}:{ticks}'; chuông Navbar hiển thị unreadCount=1; SMTP test sink nhận đúng 1 email kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 21. E2E-AUTH-0021 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0021 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) (Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service |
| 8 | **Kết quả mong đợi** | Billing trả lỗi 4xx -> AuthService.RegisterWithBillingAsync gọi userRepo.Remove(user) xóa sạch User vừa tạo khỏi JamesThewDb; UI hiện lỗi thanh toán, không có orphan user, người dùng sửa thẻ bấm lại cùng email không bị lỗi 409 Conflict! Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 22. E2E-AUTH-0022 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0022 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) (Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service |
| 8 | **Kết quả mong đợi** | Trên luồng 'Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true)': khi đi đúng hợp đồng xác thực thì đạt kết quả (Billing trả lỗi 4xx -> AuthService.RegisterWithBillingAsync gọi userRepo.Remove(user) xóa sạch User vừa tạo khỏi JamesThewDb; UI hiện lỗi thanh toán, không có orphan user, người dùng sửa thẻ bấm lại cùng email không bị lỗi 409 Conflict!); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 23. E2E-AUTH-0023 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0023 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) (Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true)' vẫn hoàn tất đúng thiết kế không văng 500: Billing trả lỗi 4xx -> AuthService.RegisterWithBillingAsync gọi userRepo.Remove(user) xóa sạch User vừa tạo khỏi JamesThewDb; UI hiện lỗi thanh toán, không có orphan user, người dùng sửa thẻ bấm lại cùng email không bị lỗi 409 Conflict! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 24. E2E-AUTH-0024 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0024 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) (Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service |
| 8 | **Kết quả mong đợi** | Khi 'Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Billing trả lỗi 4xx -> AuthService.RegisterWithBillingAsync gọi userRepo.Remove(user) xóa sạch User vừa tạo khỏi JamesThewDb; UI hiện lỗi thanh toán, không có orphan user, người dùng sửa thẻ bấm lại cùng email không bị lỗi 409 Conflict! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 25. E2E-AUTH-0025 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0025 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) [E2E-AUTH-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Bù trừ giao dịch (Compensating Delete) khi Payment từ chối thẻ (400/402 IsClientError=true) (Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Thẻ bị từ chối / sai Luhn / hết hạn trên payment-service |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Billing trả lỗi 4xx -> AuthService.RegisterWithBillingAsync gọi userRepo.Remove(user) xóa sạch User vừa tạo khỏi JamesThewDb; UI hiện lỗi thanh toán, không có orphan user, người dùng sửa thẻ bấm lại cùng email không bị lỗi 409 Conflict! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 26. E2E-AUTH-0026 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0026 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile (billing-service tạm dừng hoặc trễ quá HttpClient timeout) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); billing-service tạm dừng hoặc trễ quá HttpClient timeout |
| 8 | **Kết quả mong đợi** | AuthService giữ bản ghi User (SubscriptionEndDate=null) và trả thông điệp 'Your account was created, but the subscription is still pending. Sign in and retry checkout from your profile.'; UI không báo thành công giả, người dùng đăng nhập vào /profile gia hạn hoàn tất được. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 27. E2E-AUTH-0027 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0027 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile (billing-service tạm dừng hoặc trễ quá HttpClient timeout) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); billing-service tạm dừng hoặc trễ quá HttpClient timeout |
| 8 | **Kết quả mong đợi** | Trên luồng 'Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile': khi đi đúng hợp đồng xác thực thì đạt kết quả (AuthService giữ bản ghi User (SubscriptionEndDate=null) và trả thông điệp 'Your account was created, but the subscription is still pending. Sign in and retry checkout from your profile.'; UI không báo thành công giả, người dùng đăng nhập vào /profile gia hạn hoàn tất được.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 28. E2E-AUTH-0028 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0028 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile (billing-service tạm dừng hoặc trễ quá HttpClient timeout) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); billing-service tạm dừng hoặc trễ quá HttpClient timeout |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile' vẫn hoàn tất đúng thiết kế không văng 500: AuthService giữ bản ghi User (SubscriptionEndDate=null) và trả thông điệp 'Your account was created, but the subscription is still pending. Sign in and retry checkout from your profile.'; UI không báo thành công giả, người dùng đăng nhập vào /profile gia hạn hoàn tất được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 29. E2E-AUTH-0029 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0029 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile (billing-service tạm dừng hoặc trễ quá HttpClient timeout) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); billing-service tạm dừng hoặc trễ quá HttpClient timeout |
| 8 | **Kết quả mong đợi** | Khi 'Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: AuthService giữ bản ghi User (SubscriptionEndDate=null) và trả thông điệp 'Your account was created, but the subscription is still pending. Sign in and retry checkout from your profile.'; UI không báo thành công giả, người dùng đăng nhập vào /profile gia hạn hoàn tất được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 30. E2E-AUTH-0030 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0030 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile [E2E-AUTH-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Kiểm toán Saga khi Billing timeout hoặc trả 503 (!IsClientError): giữ tài khoản trạng thái Pending và hướng dẫn hoàn tất từ /profile (billing-service tạm dừng hoặc trễ quá HttpClient timeout) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); billing-service tạm dừng hoặc trễ quá HttpClient timeout |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: AuthService giữ bản ghi User (SubscriptionEndDate=null) và trả thông điệp 'Your account was created, but the subscription is still pending. Sign in and retry checkout from your profile.'; UI không báo thành công giả, người dùng đăng nhập vào /profile gia hạn hoàn tất được. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 31. E2E-AUTH-0031 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0031 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) (email đã tồn tại trong JamesThewDb) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); email đã tồn tại trong JamesThewDb |
| 8 | **Kết quả mong đợi** | AuthController trả 409 Conflict 'An account with this email address already exists.'; tuyệt đối KHÔNG gọi sang billing-service hay payment-service. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 32. E2E-AUTH-0032 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0032 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) (email đã tồn tại trong JamesThewDb) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); email đã tồn tại trong JamesThewDb |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict)': khi đi đúng hợp đồng xác thực thì đạt kết quả (AuthController trả 409 Conflict 'An account with this email address already exists.'; tuyệt đối KHÔNG gọi sang billing-service hay payment-service.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 33. E2E-AUTH-0033 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0033 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) (email đã tồn tại trong JamesThewDb) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); email đã tồn tại trong JamesThewDb |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict)' vẫn hoàn tất đúng thiết kế không văng 500: AuthController trả 409 Conflict 'An account with this email address already exists.'; tuyệt đối KHÔNG gọi sang billing-service hay payment-service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 34. E2E-AUTH-0034 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0034 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) (email đã tồn tại trong JamesThewDb) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); email đã tồn tại trong JamesThewDb |
| 8 | **Kết quả mong đợi** | Khi 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: AuthController trả 409 Conflict 'An account with this email address already exists.'; tuyệt đối KHÔNG gọi sang billing-service hay payment-service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 35. E2E-AUTH-0035 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0035 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) [E2E-AUTH-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Email (HTTP 409 Conflict) (email đã tồn tại trong JamesThewDb) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); email đã tồn tại trong JamesThewDb |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: AuthController trả 409 Conflict 'An account with this email address already exists.'; tuyệt đối KHÔNG gọi sang billing-service hay payment-service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 36. E2E-AUTH-0036 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0036 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) (username đã tồn tại (khác hoa/thường)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); username đã tồn tại (khác hoa/thường) |
| 8 | **Kết quả mong đợi** | AuthController trả 409 Conflict 'Username is already taken.'; không phát sinh bản ghi Billing/Payment. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 37. E2E-AUTH-0037 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0037 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) (username đã tồn tại (khác hoa/thường)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); username đã tồn tại (khác hoa/thường) |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict)': khi đi đúng hợp đồng xác thực thì đạt kết quả (AuthController trả 409 Conflict 'Username is already taken.'; không phát sinh bản ghi Billing/Payment.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 38. E2E-AUTH-0038 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0038 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) (username đã tồn tại (khác hoa/thường)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); username đã tồn tại (khác hoa/thường) |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict)' vẫn hoàn tất đúng thiết kế không văng 500: AuthController trả 409 Conflict 'Username is already taken.'; không phát sinh bản ghi Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 39. E2E-AUTH-0039 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0039 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) (username đã tồn tại (khác hoa/thường)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); username đã tồn tại (khác hoa/thường) |
| 8 | **Kết quả mong đợi** | Khi 'Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: AuthController trả 409 Conflict 'Username is already taken.'; không phát sinh bản ghi Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 40. E2E-AUTH-0040 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0040 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) [E2E-AUTH-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Chống tạo trùng tài khoản & trùng giao dịch khi trùng Username (HTTP 409 Conflict) (username đã tồn tại (khác hoa/thường)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); username đã tồn tại (khác hoa/thường) |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: AuthController trả 409 Conflict 'Username is already taken.'; không phát sinh bản ghi Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 41. E2E-AUTH-0041 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0041 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout (Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment |
| 8 | **Kết quả mong đợi** | Button UI khóa loading; ở tầng service, khóa Idempotency đảm bảo PaymentDbContext chỉ ghi nhận đúng 1 giao dịch thu tiền duy nhất. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 42. E2E-AUTH-0042 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0042 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout (Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout': khi đi đúng hợp đồng xác thực thì đạt kết quả (Button UI khóa loading; ở tầng service, khóa Idempotency đảm bảo PaymentDbContext chỉ ghi nhận đúng 1 giao dịch thu tiền duy nhất.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 43. E2E-AUTH-0043 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0043 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout (Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout' vẫn hoàn tất đúng thiết kế không văng 500: Button UI khóa loading; ở tầng service, khóa Idempotency đảm bảo PaymentDbContext chỉ ghi nhận đúng 1 giao dịch thu tiền duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 44. E2E-AUTH-0044 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0044 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout (Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment |
| 8 | **Kết quả mong đợi** | Khi 'Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Button UI khóa loading; ở tầng service, khóa Idempotency đảm bảo PaymentDbContext chỉ ghi nhận đúng 1 giao dịch thu tiền duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 45. E2E-AUTH-0045 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0045 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout [E2E-AUTH-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Chống trừ tiền kép (Idempotency) khi bấm đúp hoặc mạng chập chờn phát lại cùng yêu cầu checkout (Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Rapid double submit trên /register hoặc replay Idempotency-Key giữa Identity -> Billing -> Payment |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Button UI khóa loading; ở tầng service, khóa Idempotency đảm bảo PaymentDbContext chỉ ghi nhận đúng 1 giao dịch thu tiền duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 46. E2E-AUTH-0046 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0046 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) (PAN sentinel '4000123456789010', CVV sentinel '789') qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); PAN sentinel '4000123456789010', CVV sentinel '789' |
| 8 | **Kết quả mong đợi** | Quét toàn bộ bảng SQL (JamesThewDb, BillingDb, PaymentDb), payload Outbox RabbitMQ, localStorage và container logs: KHÔNG nơi nào xuất hiện PAN 16 số hoặc CVV '789'; chỉ tồn tại CardLast4='9010'. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 47. E2E-AUTH-0047 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0047 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) (PAN sentinel '4000123456789010', CVV sentinel '789') qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); PAN sentinel '4000123456789010', CVV sentinel '789' |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB)': khi đi đúng hợp đồng xác thực thì đạt kết quả (Quét toàn bộ bảng SQL (JamesThewDb, BillingDb, PaymentDb), payload Outbox RabbitMQ, localStorage và container logs: KHÔNG nơi nào xuất hiện PAN 16 số hoặc CVV '789'; chỉ tồn tại CardLast4='9010'.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 48. E2E-AUTH-0048 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0048 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) (PAN sentinel '4000123456789010', CVV sentinel '789') qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); PAN sentinel '4000123456789010', CVV sentinel '789' |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB)' vẫn hoàn tất đúng thiết kế không văng 500: Quét toàn bộ bảng SQL (JamesThewDb, BillingDb, PaymentDb), payload Outbox RabbitMQ, localStorage và container logs: KHÔNG nơi nào xuất hiện PAN 16 số hoặc CVV '789'; chỉ tồn tại CardLast4='9010'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 49. E2E-AUTH-0049 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0049 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) (PAN sentinel '4000123456789010', CVV sentinel '789') qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); PAN sentinel '4000123456789010', CVV sentinel '789' |
| 8 | **Kết quả mong đợi** | Khi 'Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Quét toàn bộ bảng SQL (JamesThewDb, BillingDb, PaymentDb), payload Outbox RabbitMQ, localStorage và container logs: KHÔNG nơi nào xuất hiện PAN 16 số hoặc CVV '789'; chỉ tồn tại CardLast4='9010'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 50. E2E-AUTH-0050 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0050 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) [E2E-AUTH-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Tuân thủ PCI-DSS xuyên suốt 4 tầng (Browser -> Gateway -> Identity -> Billing -> Payment -> Logs/DB) (PAN sentinel '4000123456789010', CVV sentinel '789') qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); PAN sentinel '4000123456789010', CVV sentinel '789' |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Quét toàn bộ bảng SQL (JamesThewDb, BillingDb, PaymentDb), payload Outbox RabbitMQ, localStorage và container logs: KHÔNG nơi nào xuất hiện PAN 16 số hoặc CVV '789'; chỉ tồn tại CardLast4='9010'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 51. E2E-AUTH-0051 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0051 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong (Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq |
| 8 | **Kết quả mong đợi** | HTTP 201 vẫn thành công; bản tin nằm an toàn trong BillingOutboxMessages; trong khi chờ broker sống lại, Catalog vẫn cho phép đọc Paid qua Billing HTTP fallback; khi RabbitMQ phục hồi, Outbox tự phát sự kiện và đồng bộ hết các consumer. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 52. E2E-AUTH-0052 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0052 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong (Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq |
| 8 | **Kết quả mong đợi** | Trên luồng 'Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong': khi đi đúng hợp đồng xác thực thì đạt kết quả (HTTP 201 vẫn thành công; bản tin nằm an toàn trong BillingOutboxMessages; trong khi chờ broker sống lại, Catalog vẫn cho phép đọc Paid qua Billing HTTP fallback; khi RabbitMQ phục hồi, Outbox tự phát sự kiện và đồng bộ hết các consumer.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 53. E2E-AUTH-0053 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0053 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong (Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong' vẫn hoàn tất đúng thiết kế không văng 500: HTTP 201 vẫn thành công; bản tin nằm an toàn trong BillingOutboxMessages; trong khi chờ broker sống lại, Catalog vẫn cho phép đọc Paid qua Billing HTTP fallback; khi RabbitMQ phục hồi, Outbox tự phát sự kiện và đồng bộ hết các consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 54. E2E-AUTH-0054 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0054 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong (Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq |
| 8 | **Kết quả mong đợi** | Khi 'Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: HTTP 201 vẫn thành công; bản tin nằm an toàn trong BillingOutboxMessages; trong khi chờ broker sống lại, Catalog vẫn cho phép đọc Paid qua Billing HTTP fallback; khi RabbitMQ phục hồi, Outbox tự phát sự kiện và đồng bộ hết các consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 55. E2E-AUTH-0055 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0055 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong [E2E-AUTH-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Khôi phục bền vững Outbox khi RabbitMQ sập đúng lúc vừa thanh toán đăng ký xong (Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Dừng container rabbitmq 15s trong lúc POST /api/auth/register -> khởi động lại rabbitmq |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: HTTP 201 vẫn thành công; bản tin nằm an toàn trong BillingOutboxMessages; trong khi chờ broker sống lại, Catalog vẫn cho phép đọc Paid qua Billing HTTP fallback; khi RabbitMQ phục hồi, Outbox tự phát sự kiện và đồng bộ hết các consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 56. E2E-AUTH-0056 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0056 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment (Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey |
| 8 | **Kết quả mong đợi** | Khi khớp khóa: luồng checkout thông suốt; khi thiếu/sai khóa nội bộ: service đích chặn 401/403, không cho phép tạo giao dịch trái phép. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 57. E2E-AUTH-0057 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0057 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment (Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey |
| 8 | **Kết quả mong đợi** | Trên luồng 'Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment': khi đi đúng hợp đồng xác thực thì đạt kết quả (Khi khớp khóa: luồng checkout thông suốt; khi thiếu/sai khóa nội bộ: service đích chặn 401/403, không cho phép tạo giao dịch trái phép.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 58. E2E-AUTH-0058 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0058 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment (Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment' vẫn hoàn tất đúng thiết kế không văng 500: Khi khớp khóa: luồng checkout thông suốt; khi thiếu/sai khóa nội bộ: service đích chặn 401/403, không cho phép tạo giao dịch trái phép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 59. E2E-AUTH-0059 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0059 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment (Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey |
| 8 | **Kết quả mong đợi** | Khi 'Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Khi khớp khóa: luồng checkout thông suốt; khi thiếu/sai khóa nội bộ: service đích chặn 401/403, không cho phép tạo giao dịch trái phép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 60. E2E-AUTH-0060 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0060 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment [E2E-AUTH-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Xác thực khóa nội bộ X-Service-Key giữa Identity -> Billing và Billing -> Payment (Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Hợp lệ trong stack chuẩn vs giả lập lệch Billing__ServiceKey |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Khi khớp khóa: luồng checkout thông suốt; khi thiếu/sai khóa nội bộ: service đích chặn 401/403, không cho phép tạo giao dịch trái phép. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 61. E2E-AUTH-0061 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0061 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn (Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày) |
| 8 | **Kết quả mong đợi** | Hạn mới được cộng nối tiếp thành +40 ngày; đồng bộ qua Outbox subscription.activated cập nhật lại Redis TTL và SQL projection trên Catalog & Notification. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 62. E2E-AUTH-0062 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0062 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn (Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày) |
| 8 | **Kết quả mong đợi** | Trên luồng 'Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn': khi đi đúng hợp đồng xác thực thì đạt kết quả (Hạn mới được cộng nối tiếp thành +40 ngày; đồng bộ qua Outbox subscription.activated cập nhật lại Redis TTL và SQL projection trên Catalog & Notification.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 63. E2E-AUTH-0063 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0063 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn (Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày) |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn' vẫn hoàn tất đúng thiết kế không văng 500: Hạn mới được cộng nối tiếp thành +40 ngày; đồng bộ qua Outbox subscription.activated cập nhật lại Redis TTL và SQL projection trên Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 64. E2E-AUTH-0064 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0064 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn (Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày) |
| 8 | **Kết quả mong đợi** | Khi 'Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Hạn mới được cộng nối tiếp thành +40 ngày; đồng bộ qua Outbox subscription.activated cập nhật lại Redis TTL và SQL projection trên Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 65. E2E-AUTH-0065 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0065 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn [E2E-AUTH-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Gia hạn gói thành viên từ /profile (POST /api/users/subscription/renew + header Idempotency-Key) cộng dồn ngày hết hạn (Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Member còn 10 ngày -> gia hạn thêm MONTHLY (+30 ngày) |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Hạn mới được cộng nối tiếp thành +40 ngày; đồng bộ qua Outbox subscription.activated cập nhật lại Redis TTL và SQL projection trên Catalog & Notification. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 66. E2E-AUTH-0066 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0066 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức (Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Redis key 'catalog:entitlement:{userId}' được ghi đè IsActive=true; /recipes/502 chuyển từ 30% PREVIEW sang 100% FULL không cần đăng xuất. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 67. E2E-AUTH-0067 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0067 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức (Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên luồng 'Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức': khi đi đúng hợp đồng xác thực thì đạt kết quả (Redis key 'catalog:entitlement:{userId}' được ghi đè IsActive=true; /recipes/502 chuyển từ 30% PREVIEW sang 100% FULL không cần đăng xuất.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 68. E2E-AUTH-0068 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0068 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức (Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức' vẫn hoàn tất đúng thiết kế không văng 500: Redis key 'catalog:entitlement:{userId}' được ghi đè IsActive=true; /recipes/502 chuyển từ 30% PREVIEW sang 100% FULL không cần đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 69. E2E-AUTH-0069 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0069 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức (Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi 'Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Redis key 'catalog:entitlement:{userId}' được ghi đè IsActive=true; /recipes/502 chuyển từ 30% PREVIEW sang 100% FULL không cần đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 70. E2E-AUTH-0070 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0070 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức [E2E-AUTH-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Member đã hết hạn gia hạn lại từ /profile mở khóa lại công thức Paid ngay lập tức (Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Member expired (daysRemaining=0) -> Renew YEARLY -> mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Redis key 'catalog:entitlement:{userId}' được ghi đè IsActive=true; /recipes/502 chuyển từ 30% PREVIEW sang 100% FULL không cần đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 71. E2E-AUTH-0071 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0071 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey (Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal |
| 8 | **Kết quả mong đợi** | ProfilePage gửi cùng header Idempotency-Key; Billing/Payment trả lại kết quả giao dịch đầu tiên nếu đã xử lý, không trừ tiền 2 lần. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 72. E2E-AUTH-0072 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0072 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey (Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal |
| 8 | **Kết quả mong đợi** | Trên luồng 'Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey': khi đi đúng hợp đồng xác thực thì đạt kết quả (ProfilePage gửi cùng header Idempotency-Key; Billing/Payment trả lại kết quả giao dịch đầu tiên nếu đã xử lý, không trừ tiền 2 lần.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 73. E2E-AUTH-0073 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0073 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey (Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey' vẫn hoàn tất đúng thiết kế không văng 500: ProfilePage gửi cùng header Idempotency-Key; Billing/Payment trả lại kết quả giao dịch đầu tiên nếu đã xử lý, không trừ tiền 2 lần. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 74. E2E-AUTH-0074 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0074 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey (Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal |
| 8 | **Kết quả mong đợi** | Khi 'Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: ProfilePage gửi cùng header Idempotency-Key; Billing/Payment trả lại kết quả giao dịch đầu tiên nếu đã xử lý, không trừ tiền 2 lần. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 75. E2E-AUTH-0075 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0075 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey [E2E-AUTH-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Retry gia hạn trên /profile sau lỗi timeout mạng sử dụng lại đúng renewIdempotencyKey (Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Lần 1 timeout mạng client -> bấm Pay lại lần 2 trong cùng modal |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: ProfilePage gửi cùng header Idempotency-Key; Billing/Payment trả lại kết quả giao dịch đầu tiên nếu đã xử lý, không trừ tiền 2 lần. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 76. E2E-AUTH-0076 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0076 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn (1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); 1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100) |
| 8 | **Kết quả mong đợi** | Tổng doanh thu tăng đúng $110.00; Admin Commission tăng $11.00 (10%); Chef Share tăng $99.00 (90%) không lệch một xu. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 77. E2E-AUTH-0077 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0077 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn (1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); 1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100) |
| 8 | **Kết quả mong đợi** | Trên luồng 'Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn': khi đi đúng hợp đồng xác thực thì đạt kết quả (Tổng doanh thu tăng đúng $110.00; Admin Commission tăng $11.00 (10%); Chef Share tăng $99.00 (90%) không lệch một xu.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 78. E2E-AUTH-0078 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0078 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn (1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); 1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100) |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn' vẫn hoàn tất đúng thiết kế không văng 500: Tổng doanh thu tăng đúng $110.00; Admin Commission tăng $11.00 (10%); Chef Share tăng $99.00 (90%) không lệch một xu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 79. E2E-AUTH-0079 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0079 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn (1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); 1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100) |
| 8 | **Kết quả mong đợi** | Khi 'Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Tổng doanh thu tăng đúng $110.00; Admin Commission tăng $11.00 (10%); Chef Share tăng $99.00 (90%) không lệch một xu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 80. E2E-AUTH-0080 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0080 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn [E2E-AUTH-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Phản chiếu doanh thu tức thì trên Admin Overview (/admin?tab=overview -> GET /api/users/admin/revenue) sau đăng ký & gia hạn (1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100)) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); 1 đăng ký MONTHLY ($10) + 1 đăng ký YEARLY ($100) |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Tổng doanh thu tăng đúng $110.00; Admin Commission tăng $11.00 (10%); Chef Share tăng $99.00 (90%) không lệch một xu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 81. E2E-AUTH-0081 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0081 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY'). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') (Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register |
| 8 | **Kết quả mong đợi** | AuthController ModelState / AuthService chặn HTTP 400 kèm danh sách lỗi rõ ràng; không chạm tới Billing/Payment. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 82. E2E-AUTH-0082 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0082 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY'). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') (Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register |
| 8 | **Kết quả mong đợi** | Trên luồng 'Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY')': khi đi đúng hợp đồng xác thực thì đạt kết quả (AuthController ModelState / AuthService chặn HTTP 400 kèm danh sách lỗi rõ ràng; không chạm tới Billing/Payment.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 83. E2E-AUTH-0083 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0083 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY'). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') (Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY')' vẫn hoàn tất đúng thiết kế không văng 500: AuthController ModelState / AuthService chặn HTTP 400 kèm danh sách lỗi rõ ràng; không chạm tới Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 84. E2E-AUTH-0084 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0084 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY'). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') (Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register |
| 8 | **Kết quả mong đợi** | Khi 'Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY')' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: AuthController ModelState / AuthService chặn HTTP 400 kèm danh sách lỗi rõ ràng; không chạm tới Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 85. E2E-AUTH-0085 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0085 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') [E2E-AUTH-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY'). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Validation dữ liệu đầu vào xuyên tầng (mật khẩu < 6 ký tự, email sai format, planType lạ 'WEEKLY') (Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Bypass client validation gửi trực tiếp qua Gateway tới /api/auth/register |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: AuthController ModelState / AuthService chặn HTTP 400 kèm danh sách lỗi rõ ràng; không chạm tới Billing/Payment. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 86. E2E-AUTH-0086 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0086 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) (Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body |
| 8 | **Kết quả mong đợi** | Backend bỏ qua hoàn toàn các trường chèn lậu; tài khoản tạo ra luôn là Role='MEMBER' và bị thu đúng giá niêm yết $10 hoặc $100. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 87. E2E-AUTH-0087 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0087 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) (Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR)': khi đi đúng hợp đồng xác thực thì đạt kết quả (Backend bỏ qua hoàn toàn các trường chèn lậu; tài khoản tạo ra luôn là Role='MEMBER' và bị thu đúng giá niêm yết $10 hoặc $100.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 88. E2E-AUTH-0088 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0088 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) (Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR)' vẫn hoàn tất đúng thiết kế không văng 500: Backend bỏ qua hoàn toàn các trường chèn lậu; tài khoản tạo ra luôn là Role='MEMBER' và bị thu đúng giá niêm yết $10 hoặc $100. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 89. E2E-AUTH-0089 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0089 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) (Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body |
| 8 | **Kết quả mong đợi** | Khi 'Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR)' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Backend bỏ qua hoàn toàn các trường chèn lậu; tài khoản tạo ra luôn là Role='MEMBER' và bị thu đúng giá niêm yết $10 hoặc $100. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 90. E2E-AUTH-0090 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0090 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) [E2E-AUTH-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Chống giả mạo Role / UserId / Amount trong payload JSON POST /api/auth/register (Mass-Assignment / IDOR) (Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Chèn thêm '"role":"ADMIN","amount":0.01,"isActive":true' vào body |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Backend bỏ qua hoàn toàn các trường chèn lậu; tài khoản tạo ra luôn là Role='MEMBER' và bị thu đúng giá niêm yết $10 hoặc $100. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 91. E2E-AUTH-0091 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0091 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt (Origin http://localhost:3000 -> Gateway :8000 -> backend :5000) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); Origin http://localhost:3000 -> Gateway :8000 -> backend :5000 |
| 8 | **Kết quả mong đợi** | Header Access-Control-Allow-Credentials: true, Access-Control-Allow-Origin khớp origin; trình duyệt lưu cookie refreshToken với cờ HttpOnly, SameSite phù hợp và Path=/api/auth. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 92. E2E-AUTH-0092 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0092 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt (Origin http://localhost:3000 -> Gateway :8000 -> backend :5000) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); Origin http://localhost:3000 -> Gateway :8000 -> backend :5000 |
| 8 | **Kết quả mong đợi** | Trên luồng 'Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt': khi đi đúng hợp đồng xác thực thì đạt kết quả (Header Access-Control-Allow-Credentials: true, Access-Control-Allow-Origin khớp origin; trình duyệt lưu cookie refreshToken với cờ HttpOnly, SameSite phù hợp và Path=/api/auth.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 93. E2E-AUTH-0093 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0093 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt (Origin http://localhost:3000 -> Gateway :8000 -> backend :5000) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); Origin http://localhost:3000 -> Gateway :8000 -> backend :5000 |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt' vẫn hoàn tất đúng thiết kế không văng 500: Header Access-Control-Allow-Credentials: true, Access-Control-Allow-Origin khớp origin; trình duyệt lưu cookie refreshToken với cờ HttpOnly, SameSite phù hợp và Path=/api/auth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 94. E2E-AUTH-0094 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0094 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt (Origin http://localhost:3000 -> Gateway :8000 -> backend :5000) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); Origin http://localhost:3000 -> Gateway :8000 -> backend :5000 |
| 8 | **Kết quả mong đợi** | Khi 'Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: Header Access-Control-Allow-Credentials: true, Access-Control-Allow-Origin khớp origin; trình duyệt lưu cookie refreshToken với cờ HttpOnly, SameSite phù hợp và Path=/api/auth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 95. E2E-AUTH-0095 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0095 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt [E2E-AUTH-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Truyền đúng CORS credentials & Set-Cookie HttpOnly refreshToken từ Identity xuyên qua YARP Gateway về trình duyệt (Origin http://localhost:3000 -> Gateway :8000 -> backend :5000) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); Origin http://localhost:3000 -> Gateway :8000 -> backend :5000 |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: Header Access-Control-Allow-Credentials: true, Access-Control-Allow-Origin khớp origin; trình duyệt lưu cookie refreshToken với cờ HttpOnly, SameSite phù hợp và Path=/api/auth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 96. E2E-AUTH-0096 — Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0096 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)': Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace).<br>2. Thực hiện kịch bản: Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên (10 browser contexts song song) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> SQL/Redis/Outbox)' (Chromium 1280x800; stack healthy; full trace); 10 browser contexts song song |
| 8 | **Kết quả mong đợi** | 10/10 tài khoản nhận đúng JWT và cookie riêng của mình, 10 bản ghi Payment khớp đúng từng UserId, 10 sự kiện Outbox được tiêu thụ đầy đủ. Đối chiếu hậu kiểm xác nhận trạng thái UI, cookie/localStorage, các bảng SQL (Identity/Billing/Payment) và hàng đợi Outbox hội tụ nhất quán 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 97. E2E-AUTH-0097 — Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0097 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway': Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check).<br>2. Thực hiện kịch bản: Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên (10 browser contexts song song) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chặn Giả mạo Biên & Rào chắn Xác thực tại Gateway' (Gateway :8000 security boundary; spoofed X-User-Role/X-Service-Key check); 10 browser contexts song song |
| 8 | **Kết quả mong đợi** | Trên luồng 'Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên': khi đi đúng hợp đồng xác thực thì đạt kết quả (10/10 tài khoản nhận đúng JWT và cookie riêng của mình, 10 bản ghi Payment khớp đúng từng UserId, 10 sự kiện Outbox được tiêu thụ đầy đủ.); nếu client bên ngoài cố chèn lậu header X-User-Role: ADMIN, sửa giá tiền hoặc thiếu khóa nội bộ X-Service-Key thì Gateway/service chặn cứng, không phát sinh gói VIP hay giao dịch giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 98. E2E-AUTH-0098 — Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0098 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms': Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency).<br>2. Thực hiện kịch bản: Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên (10 browser contexts song song) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Cache Lạnh (FLUSHDB Redis) & Độ trễ Mạng 400ms' (FLUSHDB Redis trước giao dịch; 400ms RTT latency); 10 browser contexts song song |
| 8 | **Kết quả mong đợi** | Ngay cả khi Redis vừa FLUSHDB trống hoàn toàn và mạng có độ trễ 400ms, hành trình 'Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên' vẫn hoàn tất đúng thiết kế không văng 500: 10/10 tài khoản nhận đúng JWT và cookie riêng của mình, 10 bản ghi Payment khớp đúng từng UserId, 10 sự kiện Outbox được tiêu thụ đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 99. E2E-AUTH-0099 — Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0099 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)': Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId).<br>2. Thực hiện kịch bản: Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên (10 browser contexts song song) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh, Gửi Lặp & Lũy đẳng (Idempotency / Replay Guard)' (Rapid double-trigger & replay Idempotency-Key / Outbox MessageId); 10 browser contexts song song |
| 8 | **Kết quả mong đợi** | Khi 'Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên' bị kích hoạt đúp hoặc phát lại bản tin Outbox/Idempotency-Key: hệ thống khử trùng nguyên tử, không bao giờ trừ tiền kép hay tạo bản ghi mồ côi, bảo toàn đúng kết quả: 10/10 tài khoản nhận đúng JWT và cookie riêng của mình, 10 bản ghi Payment khớp đúng từng UserId, 10 sự kiện Outbox được tiêu thụ đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |

### 100. E2E-AUTH-0100 — Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-AUTH-0100 |
| 3 | **Tên kiểm thử** | Hành trình Đăng ký & Checkout [Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800] — Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên [E2E-AUTH-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E luồng đăng ký & thanh toán qua Gateway ở nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800': Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường nhánh 'Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit).<br>2. Thực hiện kịch bản: Đăng ký đồng thời 10 người dùng khác nhau (5 MONTHLY, 5 YEARLY) qua Gateway không xung đột khóa DB hay rò rỉ phiên (10 browser contexts song song) qua API Gateway :8000.<br>3. Theo dõi chuỗi gọi Identity -> Billing -> Payment và Outbox RabbitMQ.<br>4. Đối chiếu trạng thái UI, cookie/localStorage, SQL DBs, Redis và container logs. |
| 7 | **Dữ liệu để kiểm thử** | branch='Toàn vẹn Unicode/XSS, Kiểm toán Log PCI-DSS & Mobile 360x800' (Mobile 360x800; UTF-8 Vietnamese input + PAN/CVV log scrub audit); 10 browser contexts song song |
| 8 | **Kết quả mong đợi** | Trên viewport Mobile 360x800 với họ tên Unicode tiếng Việt: giao diện không tràn ngang, PAN/CVV không xuất hiện trong console/logs/Outbox, và đạt chuẩn: 10/10 tài khoản nhận đúng JWT và cookie riêng của mình, 10 bản ghi Payment khớp đúng từng UserId, 10 sự kiện Outbox được tiêu thụ đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RegisterPage.jsx -> Gateway /api/auth/register -> AuthService.RegisterWithBillingAsync -> billing-service -> payment-service -> RabbitMQ subscription.activated. |
