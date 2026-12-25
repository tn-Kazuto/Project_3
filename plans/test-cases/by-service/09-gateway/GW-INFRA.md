# GW-INFRA — SignalR WebSockets, Swagger OpenAPI, /health Liveness, Cô lập lỗi Bulkhead & Container Security

- **Service:** `09-gateway` — API Gateway (YARP Reverse Proxy .NET 10)
- **Phạm vi định tuyến / Middleware:** `/hub/notifications` & `/hub/contests` (`notification-cluster`) vs `/hub/{**catch-all}` (`backend-cluster`), `/swagger/{**catch-all}`, `GET/HEAD /health`, xử lý lỗi `502`/`504`/`RequestAborted`, `gateway/Dockerfile`
- **Mã nguồn đối chiếu:** `gateway/Program.cs`, `gateway/appsettings.json`, `gateway/Dockerfile`, `docker-compose.yml`
- **Fixture chuẩn:** SignalR WebSocket (`101 Switching Protocols` + `?access_token=`), SSE, Long Polling; fault injection dừng từng cluster kiểm tra cô lập Bulkhead 7 cluster còn lại; kiểm tra non-root `USER app`, cổng `8000` và chống proxy tunneling `CONNECT` / SSRF `Host` header.
- **Tổng số test case:** **220** (`Critical`: 59 · `Major`: 61 · `Minor`: 100)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `GW-INFRA-0001` | SignalR Gateway Proxy — Đàm phán `POST /hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT chuyển đúng về `notification-cluster` [GW-INFRA-0001] | Critical | Untested |
| 2 | `GW-INFRA-0002` | SignalR Gateway Proxy — Nâng cấp WebSocket `GET /hub/notifications?id=...&access_token=<JWT>` trả `101 Switching Protocols` xuyên qua YARP [GW-INFRA-0002] | Critical | Untested |
| 3 | `GW-INFRA-0003` | SignalR Gateway Proxy — Truyền khung tin realtime `notificationReceived` từ `notification-cluster` xuyên qua Gateway tới trình duyệt [GW-INFRA-0003] | Critical | Untested |
| 4 | `GW-INFRA-0004` | SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi đàm phán `/hub/notifications/negotiate` không có JWT [GW-INFRA-0004] | Critical | Untested |
| 5 | `GW-INFRA-0005` | SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi `?access_token=` trên `/hub/notifications` đã hết hạn [GW-INFRA-0005] | Critical | Untested |
| 6 | `GW-INFRA-0006` | SignalR Gateway Proxy — Đàm phán ẩn danh `POST /hub/contests/negotiate?negotiateVersion=1` thành công về `notification-cluster` [GW-INFRA-0006] | Critical | Untested |
| 7 | `GW-INFRA-0007` | SignalR Gateway Proxy — Nâng cấp WebSocket ẩn danh `GET /hub/contests` và gọi hai chiều `JoinContestChannel(3001)` xuyên qua Gateway [GW-INFRA-0007] | Critical | Untested |
| 8 | `GW-INFRA-0008` | SignalR Gateway Proxy — Gọi `LeaveContestChannel(3001)` qua kết nối WebSocket Gateway ngừng nhận tin bình chọn tức thì [GW-INFRA-0008] | Major | Untested |
| 9 | `GW-INFRA-0009` | SignalR Gateway Proxy — Định tuyến fallback `signalr-route` (`Order: 0`): `/hub/legacy-chat/negotiate` đi về `backend-cluster`, KHÔNG vào `notification-cluster` [GW-INFRA-0009] | Critical | Untested |
| 10 | `GW-INFRA-0010` | SignalR Gateway Proxy — Exact root `/hub/notifications` (không có subpath) khớp `notification-hub-root-route` (`Order: -2`) cho kết nối WebSocket trực tiếp `skipNegotiation: true` [GW-INFRA-0010] | Critical | Untested |
| 11 | `GW-INFRA-0011` | SignalR Gateway Proxy — Exact root `/hub/contests` với `skipNegotiation: true` khớp `contest-hub-root-route` (`Order: -2`) [GW-INFRA-0011] | Critical | Untested |
| 12 | `GW-INFRA-0012` | SignalR Gateway Proxy — Fallback transport Server-Sent Events (SSE) trên `/hub/notifications` hoạt động không bị YARP nén hay gom đệm (buffering) [GW-INFRA-0012] | Major | Untested |
| 13 | `GW-INFRA-0013` | SignalR Gateway Proxy — Fallback transport Long Polling trên `/hub/contests` giữ kết nối chờ và trả dữ liệu đúng chuẩn [GW-INFRA-0013] | Major | Untested |
| 14 | `GW-INFRA-0014` | SignalR Gateway Proxy — Fallback transport Long Polling gửi lệnh `DELETE /hub/notifications?id=...` khi ngắt kết nối được forward đầy đủ [GW-INFRA-0014] | Major | Untested |
| 15 | `GW-INFRA-0015` | SignalR Gateway Proxy — CORS kèm Credentials trên SignalR negotiate từ `http://localhost:3000` [GW-INFRA-0015] | Critical | Untested |
| 16 | `GW-INFRA-0016` | SignalR Gateway Proxy — Chặn CORS trên SignalR negotiate từ origin lạ `https://evil.example.test` [GW-INFRA-0016] | Critical | Untested |
| 17 | `GW-INFRA-0017` | SignalR Gateway Proxy — Khi `notification-cluster` bị dừng, gọi `POST /hub/notifications/negotiate` trả `502 Bad Gateway` rõ ràng để SignalR client kích hoạt `withAutomaticReconnect` [GW-INFRA-0017] | Critical | Untested |
| 18 | `GW-INFRA-0018` | SignalR Gateway Proxy — Khi `notification-cluster` khởi động lại giữa lúc WebSocket đang mở, YARP đóng frame WebSocket sạch để client phát hiện `onclose` và tự kết nối lại [GW-INFRA-0018] | Critical | Untested |
| 19 | `GW-INFRA-0019` | SignalR Gateway Proxy — Khi trình duyệt đóng tab đột ngột, YARP chuyển tiếp tín hiệu đóng WebSocket xuống `notification-cluster` để dọn `ConnectionId` khỏi group [GW-INFRA-0019] | Major | Untested |
| 20 | `GW-INFRA-0020` | SignalR Gateway Proxy — Duy trì gói tin Ping/KeepAlive định kỳ của SignalR hai chiều qua Gateway trong phiên mở dài [GW-INFRA-0020] | Major | Untested |
| 21 | `GW-INFRA-0021` | SignalR Gateway Proxy — Hỗ trợ đồng thời 50 kết nối WebSocket song song qua Gateway vào `/hub/contests` mà không nghẽn thread [GW-INFRA-0021] | Major | Untested |
| 22 | `GW-INFRA-0022` | SignalR Gateway Proxy — Đồng thời 1 user mở cả `/hub/notifications` (đã xác thực) lẫn `/hub/contests` (xem cuộc thi) qua cùng cổng Gateway 8000 [GW-INFRA-0022] | Major | Untested |
| 23 | `GW-INFRA-0023` | SignalR Gateway Proxy — Truyền khung dữ liệu UTF-8 tiếng Việt dài và emoji qua WebSocket proxy không lỗi phân mảnh frame [GW-INFRA-0023] | Minor | Untested |
| 24 | `GW-INFRA-0024` | SignalR Gateway Proxy — Va chạm đường dẫn `/hub/notifications-v2/negotiate` không lọt vào `notification-cluster` mà rơi về `backend-cluster` [GW-INFRA-0024] | Major | Untested |
| 25 | `GW-INFRA-0025` | SignalR Gateway Proxy — Va chạm đường dẫn `/hub/contests-archive/negotiate` rơi về `backend-cluster` [GW-INFRA-0025] | Minor | Untested |
| 26 | `GW-INFRA-0026` | SignalR Gateway Proxy — Gửi HTTP thường `GET /hub/notifications` không kèm header `Upgrade: websocket` [GW-INFRA-0026] | Minor | Untested |
| 27 | `GW-INFRA-0027` | SignalR Gateway Proxy — Header `Sec-WebSocket-Protocol` (nếu client đàm phán subprotocol) được YARP bảo toàn hai chiều [GW-INFRA-0027] | Minor | Untested |
| 28 | `GW-INFRA-0028` | SignalR Gateway Proxy — Không ghi chuỗi `?access_token=<jwt>` nhạy cảm ra log lỗi công khai khi kết nối upstream thất bại [GW-INFRA-0028] | Critical | Untested |
| 29 | `GW-INFRA-0029` | SignalR Gateway Proxy — Đàm phán SignalR từ Vite Dev Server `http://localhost:5173` qua Gateway [GW-INFRA-0029] | Major | Untested |
| 30 | `GW-INFRA-0030` | SignalR Gateway Proxy — Đàm phán SignalR qua IPv6 loopback `[::1]:8000` trên môi trường local [GW-INFRA-0030] | Minor | Untested |
| 31 | `GW-INFRA-0031` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0031] | Major | Untested |
| 32 | `GW-INFRA-0032` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0032] | Minor | Untested |
| 33 | `GW-INFRA-0033` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0033] | Major | Untested |
| 34 | `GW-INFRA-0034` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0034] | Minor | Untested |
| 35 | `GW-INFRA-0035` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0035] | Major | Untested |
| 36 | `GW-INFRA-0036` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0036] | Minor | Untested |
| 37 | `GW-INFRA-0037` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0037] | Minor | Untested |
| 38 | `GW-INFRA-0038` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0038] | Minor | Untested |
| 39 | `GW-INFRA-0039` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0039] | Minor | Untested |
| 40 | `GW-INFRA-0040` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0040] | Minor | Untested |
| 41 | `GW-INFRA-0041` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0041] | Minor | Untested |
| 42 | `GW-INFRA-0042` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0042] | Minor | Untested |
| 43 | `GW-INFRA-0043` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0043] | Minor | Untested |
| 44 | `GW-INFRA-0044` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0044] | Minor | Untested |
| 45 | `GW-INFRA-0045` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0045] | Minor | Untested |
| 46 | `GW-INFRA-0046` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0046] | Minor | Untested |
| 47 | `GW-INFRA-0047` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0047] | Minor | Untested |
| 48 | `GW-INFRA-0048` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0048] | Minor | Untested |
| 49 | `GW-INFRA-0049` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0049] | Minor | Untested |
| 50 | `GW-INFRA-0050` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0050] | Minor | Untested |
| 51 | `GW-INFRA-0051` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0051] | Minor | Untested |
| 52 | `GW-INFRA-0052` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0052] | Minor | Untested |
| 53 | `GW-INFRA-0053` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0053] | Minor | Untested |
| 54 | `GW-INFRA-0054` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0054] | Minor | Untested |
| 55 | `GW-INFRA-0055` | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0055] | Minor | Untested |
| 56 | `GW-INFRA-0056` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0056] | Major | Untested |
| 57 | `GW-INFRA-0057` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0057] | Minor | Untested |
| 58 | `GW-INFRA-0058` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0058] | Major | Untested |
| 59 | `GW-INFRA-0059` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0059] | Minor | Untested |
| 60 | `GW-INFRA-0060` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0060] | Major | Untested |
| 61 | `GW-INFRA-0061` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0061] | Minor | Untested |
| 62 | `GW-INFRA-0062` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0062] | Minor | Untested |
| 63 | `GW-INFRA-0063` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0063] | Minor | Untested |
| 64 | `GW-INFRA-0064` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0064] | Minor | Untested |
| 65 | `GW-INFRA-0065` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0065] | Minor | Untested |
| 66 | `GW-INFRA-0066` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0066] | Minor | Untested |
| 67 | `GW-INFRA-0067` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0067] | Minor | Untested |
| 68 | `GW-INFRA-0068` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0068] | Minor | Untested |
| 69 | `GW-INFRA-0069` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0069] | Minor | Untested |
| 70 | `GW-INFRA-0070` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0070] | Minor | Untested |
| 71 | `GW-INFRA-0071` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0071] | Minor | Untested |
| 72 | `GW-INFRA-0072` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0072] | Minor | Untested |
| 73 | `GW-INFRA-0073` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0073] | Minor | Untested |
| 74 | `GW-INFRA-0074` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0074] | Minor | Untested |
| 75 | `GW-INFRA-0075` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0075] | Minor | Untested |
| 76 | `GW-INFRA-0076` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0076] | Minor | Untested |
| 77 | `GW-INFRA-0077` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0077] | Minor | Untested |
| 78 | `GW-INFRA-0078` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0078] | Minor | Untested |
| 79 | `GW-INFRA-0079` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0079] | Minor | Untested |
| 80 | `GW-INFRA-0080` | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0080] | Minor | Untested |
| 81 | `GW-INFRA-0081` | Swagger Proxy & Gateway Health — `GET /health` trả `200 OK` kèm chuỗi `'Healthy'` trực tiếp từ Gateway [GW-INFRA-0081] | Critical | Untested |
| 82 | `GW-INFRA-0082` | Swagger Proxy & Gateway Health — `HEAD /health` (khớp lệnh Docker healthcheck `wget --spider http://localhost:8000/health`) trả `200 OK` [GW-INFRA-0082] | Critical | Untested |
| 83 | `GW-INFRA-0083` | Swagger Proxy & Gateway Health — `GET /health` của Gateway VẪN trả `200 Healthy` ngay cả khi toàn bộ 8 upstream clusters đều đang dừng [GW-INFRA-0083] | Critical | Untested |
| 84 | `GW-INFRA-0084` | Swagger Proxy & Gateway Health — `GET /health` không yêu cầu JWT và bỏ qua token hỏng nếu người gọi vô tình đính kèm [GW-INFRA-0084] | Major | Untested |
| 85 | `GW-INFRA-0085` | Swagger Proxy & Gateway Health — `GET /health` hỗ trợ tham số query `?probe=k8s` mà không bị rơi sang YARP proxy [GW-INFRA-0085] | Minor | Untested |
| 86 | `GW-INFRA-0086` | Swagger Proxy & Gateway Health — `GET /health` đặt header chống lưu đệm (`Cache-Control: no-store, no-cache`) mặc định của ASP.NET HealthChecks [GW-INFRA-0086] | Major | Untested |
| 87 | `GW-INFRA-0087` | Swagger Proxy & Gateway Health — Tải cao 100 request `GET /health` đồng thời không ảnh hưởng độ trễ định tuyến API nghiệp vụ [GW-INFRA-0087] | Minor | Untested |
| 88 | `GW-INFRA-0088` | Swagger Proxy & Gateway Health — `GET /swagger/index.html` chuyển tiếp chính xác về `backend-cluster` qua `swagger-route` [GW-INFRA-0088] | Major | Untested |
| 89 | `GW-INFRA-0089` | Swagger Proxy & Gateway Health — `GET /swagger/v1/swagger.json` chuyển tiếp về `backend-cluster` trả tài liệu đặc tả OpenAPI JSON đầy đủ [GW-INFRA-0089] | Major | Untested |
| 90 | `GW-INFRA-0090` | Swagger Proxy & Gateway Health — `GET /swagger/swagger-ui.css` và `/swagger/swagger-ui-bundle.js` tải đầy đủ tài nguyên tĩnh qua Gateway [GW-INFRA-0090] | Minor | Untested |
| 91 | `GW-INFRA-0091` | Swagger Proxy & Gateway Health — `GET /swagger` (không có dấu `/` cuối) khớp `swagger-route` và bảo toàn phản hồi redirect `301/302` tới `swagger/index.html` [GW-INFRA-0091] | Major | Untested |
| 92 | `GW-INFRA-0092` | Swagger Proxy & Gateway Health — Khi `backend-cluster` ở chế độ Production tắt Swagger (trả `404`), Gateway trả đúng `404 Not Found` không tự phơi bày schema [GW-INFRA-0092] | Critical | Untested |
| 93 | `GW-INFRA-0093` | Swagger Proxy & Gateway Health — Khi `backend-cluster` ngừng hoạt động, gọi `/swagger/index.html` trả `502 Bad Gateway` an toàn [GW-INFRA-0093] | Major | Untested |
| 94 | `GW-INFRA-0094` | Swagger Proxy & Gateway Health — Đường dẫn `/api/swagger` (dưới `/api`) đi vào `api-route` chứ không vào `swagger-route` (cả hai cùng về `backend-cluster` đúng path) [GW-INFRA-0094] | Minor | Untested |
| 95 | `GW-INFRA-0095` | Swagger Proxy & Gateway Health — Gửi JWT Admin khi thử nghiệm nút 'Authorize / Try it out' từ giao diện Swagger qua Gateway xuống các microservice khác [GW-INFRA-0095] | Major | Untested |
| 96 | `GW-INFRA-0096` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0096] | Minor | Untested |
| 97 | `GW-INFRA-0097` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0097] | Minor | Untested |
| 98 | `GW-INFRA-0098` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0098] | Minor | Untested |
| 99 | `GW-INFRA-0099` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0099] | Minor | Untested |
| 100 | `GW-INFRA-0100` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0100] | Minor | Untested |
| 101 | `GW-INFRA-0101` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0101] | Minor | Untested |
| 102 | `GW-INFRA-0102` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0102] | Minor | Untested |
| 103 | `GW-INFRA-0103` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0103] | Minor | Untested |
| 104 | `GW-INFRA-0104` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0104] | Minor | Untested |
| 105 | `GW-INFRA-0105` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0105] | Minor | Untested |
| 106 | `GW-INFRA-0106` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0106] | Minor | Untested |
| 107 | `GW-INFRA-0107` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0107] | Minor | Untested |
| 108 | `GW-INFRA-0108` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0108] | Minor | Untested |
| 109 | `GW-INFRA-0109` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0109] | Minor | Untested |
| 110 | `GW-INFRA-0110` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0110] | Minor | Untested |
| 111 | `GW-INFRA-0111` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0111] | Minor | Untested |
| 112 | `GW-INFRA-0112` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0112] | Minor | Untested |
| 113 | `GW-INFRA-0113` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0113] | Minor | Untested |
| 114 | `GW-INFRA-0114` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0114] | Minor | Untested |
| 115 | `GW-INFRA-0115` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0115] | Minor | Untested |
| 116 | `GW-INFRA-0116` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0116] | Minor | Untested |
| 117 | `GW-INFRA-0117` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0117] | Minor | Untested |
| 118 | `GW-INFRA-0118` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0118] | Minor | Untested |
| 119 | `GW-INFRA-0119` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0119] | Minor | Untested |
| 120 | `GW-INFRA-0120` | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0120] | Minor | Untested |
| 121 | `GW-INFRA-0121` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0121] | Critical | Untested |
| 122 | `GW-INFRA-0122` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0122] | Major | Untested |
| 123 | `GW-INFRA-0123` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0123] | Critical | Untested |
| 124 | `GW-INFRA-0124` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0124] | Major | Untested |
| 125 | `GW-INFRA-0125` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0125] | Major | Untested |
| 126 | `GW-INFRA-0126` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0126] | Major | Untested |
| 127 | `GW-INFRA-0127` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0127] | Critical | Untested |
| 128 | `GW-INFRA-0128` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0128] | Critical | Untested |
| 129 | `GW-INFRA-0129` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0129] | Critical | Untested |
| 130 | `GW-INFRA-0130` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0130] | Major | Untested |
| 131 | `GW-INFRA-0131` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0131] | Critical | Untested |
| 132 | `GW-INFRA-0132` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0132] | Major | Untested |
| 133 | `GW-INFRA-0133` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0133] | Major | Untested |
| 134 | `GW-INFRA-0134` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0134] | Major | Untested |
| 135 | `GW-INFRA-0135` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0135] | Critical | Untested |
| 136 | `GW-INFRA-0136` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0136] | Critical | Untested |
| 137 | `GW-INFRA-0137` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0137] | Critical | Untested |
| 138 | `GW-INFRA-0138` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0138] | Major | Untested |
| 139 | `GW-INFRA-0139` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0139] | Critical | Untested |
| 140 | `GW-INFRA-0140` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0140] | Major | Untested |
| 141 | `GW-INFRA-0141` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0141] | Major | Untested |
| 142 | `GW-INFRA-0142` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0142] | Major | Untested |
| 143 | `GW-INFRA-0143` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0143] | Critical | Untested |
| 144 | `GW-INFRA-0144` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0144] | Critical | Untested |
| 145 | `GW-INFRA-0145` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0145] | Critical | Untested |
| 146 | `GW-INFRA-0146` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0146] | Major | Untested |
| 147 | `GW-INFRA-0147` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0147] | Critical | Untested |
| 148 | `GW-INFRA-0148` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0148] | Major | Untested |
| 149 | `GW-INFRA-0149` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0149] | Major | Untested |
| 150 | `GW-INFRA-0150` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0150] | Major | Untested |
| 151 | `GW-INFRA-0151` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0151] | Critical | Untested |
| 152 | `GW-INFRA-0152` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0152] | Critical | Untested |
| 153 | `GW-INFRA-0153` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0153] | Critical | Untested |
| 154 | `GW-INFRA-0154` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0154] | Major | Untested |
| 155 | `GW-INFRA-0155` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0155] | Critical | Untested |
| 156 | `GW-INFRA-0156` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0156] | Major | Untested |
| 157 | `GW-INFRA-0157` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0157] | Major | Untested |
| 158 | `GW-INFRA-0158` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0158] | Major | Untested |
| 159 | `GW-INFRA-0159` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0159] | Critical | Untested |
| 160 | `GW-INFRA-0160` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0160] | Critical | Untested |
| 161 | `GW-INFRA-0161` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0161] | Critical | Untested |
| 162 | `GW-INFRA-0162` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0162] | Major | Untested |
| 163 | `GW-INFRA-0163` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0163] | Critical | Untested |
| 164 | `GW-INFRA-0164` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0164] | Major | Untested |
| 165 | `GW-INFRA-0165` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0165] | Major | Untested |
| 166 | `GW-INFRA-0166` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0166] | Major | Untested |
| 167 | `GW-INFRA-0167` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0167] | Critical | Untested |
| 168 | `GW-INFRA-0168` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0168] | Critical | Untested |
| 169 | `GW-INFRA-0169` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0169] | Critical | Untested |
| 170 | `GW-INFRA-0170` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0170] | Major | Untested |
| 171 | `GW-INFRA-0171` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0171] | Critical | Untested |
| 172 | `GW-INFRA-0172` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0172] | Major | Untested |
| 173 | `GW-INFRA-0173` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0173] | Major | Untested |
| 174 | `GW-INFRA-0174` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0174] | Major | Untested |
| 175 | `GW-INFRA-0175` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0175] | Critical | Untested |
| 176 | `GW-INFRA-0176` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0176] | Critical | Untested |
| 177 | `GW-INFRA-0177` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0177] | Critical | Untested |
| 178 | `GW-INFRA-0178` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0178] | Major | Untested |
| 179 | `GW-INFRA-0179` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0179] | Critical | Untested |
| 180 | `GW-INFRA-0180` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0180] | Major | Untested |
| 181 | `GW-INFRA-0181` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0181] | Major | Untested |
| 182 | `GW-INFRA-0182` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0182] | Major | Untested |
| 183 | `GW-INFRA-0183` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0183] | Critical | Untested |
| 184 | `GW-INFRA-0184` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0184] | Critical | Untested |
| 185 | `GW-INFRA-0185` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile bảo mật OWASP: chạy tiến trình Gateway bằng tài khoản non-root `USER app` [GW-INFRA-0185] | Critical | Untested |
| 186 | `GW-INFRA-0186` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile chỉ mở đúng cổng `8000` (`ASPNETCORE_URLS=http://+:8000`, `EXPOSE 8000`) [GW-INFRA-0186] | Critical | Untested |
| 187 | `GW-INFRA-0187` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose cô lập mạng: 8 microservice không khai báo `ports:` ra host, mọi lưu lượng ngoài bắt buộc đi qua Gateway:8000 [GW-INFRA-0187] | Critical | Untested |
| 188 | `GW-INFRA-0188` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose `depends_on` chờ các microservice đạt `service_healthy` trước khi mở cổng Gateway [GW-INFRA-0188] | Major | Untested |
| 189 | `GW-INFRA-0189` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose bắt buộc khai báo biến bí mật `JWT_KEY` và `FRONTEND_ORIGIN` (`:?_required`) trước khi chạy [GW-INFRA-0189] | Critical | Untested |
| 190 | `GW-INFRA-0190` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile multi-stage build dùng `/p:UseAppHost=false` trên `aspnet:10.0-alpine` không chứa mã nguồn `.cs` hay SDK trong image cuối [GW-INFRA-0190] | Major | Untested |
| 191 | `GW-INFRA-0191` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải phản hồi danh mục lớn 5 MB JSON từ `catalog-cluster` qua Gateway không tràn bộ nhớ đệm [GW-INFRA-0191] | Major | Untested |
| 192 | `GW-INFRA-0192` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải request tạo vé upload media `/api/media/upload-ticket` và hoàn tất `/complete` không giữ file nhị phân 100 MiB tại Gateway [GW-INFRA-0192] | Major | Untested |
| 193 | `GW-INFRA-0193` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Gửi request JSON body lớn 10 MB vào `POST /api/recipes` được stream xuyên suốt không lỗi cắt dòng [GW-INFRA-0193] | Minor | Untested |
| 194 | `GW-INFRA-0194` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Tải đồng thời hỗn hợp 100 requests phân bổ đều qua cả 8 clusters trong cùng thời điểm [GW-INFRA-0194] | Critical | Untested |
| 195 | `GW-INFRA-0195` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Tái sử dụng kết nối TCP (`SocketsHttpHandler` connection pooling của YARP) tới các microservice nội bộ tránh cạn kiệt ephemeral ports [GW-INFRA-0195] | Major | Untested |
| 196 | `GW-INFRA-0196` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn URL quá dài (>8 KB) với mã `414 URI Too Long` hoặc `400` từ Kestrel mà không làm treo Gateway [GW-INFRA-0196] | Major | Untested |
| 197 | `GW-INFRA-0197` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn HTTP method lạ/tùy chỉnh `TRACE` hoặc `CONNECT` không cho phép proxy tunneling trái phép [GW-INFRA-0197] | Critical | Untested |
| 198 | `GW-INFRA-0198` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chặn truy cập gián tiếp vào SQL Server (1433), Redis (6379), RabbitMQ (5672) qua thao túng header `Host` tại Gateway [GW-INFRA-0198] | Critical | Untested |
| 199 | `GW-INFRA-0199` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn header `Content-Disposition` khi tương lai xuất báo cáo/tệp tải về qua Gateway [GW-INFRA-0199] | Minor | Untested |
| 200 | `GW-INFRA-0200` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn nhiều header `Set-Cookie` đồng thời trong một phản hồi (ví dụ refresh cookie + guest vote cookie) [GW-INFRA-0200] | Critical | Untested |
| 201 | `GW-INFRA-0201` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #1 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0201] | Minor | Untested |
| 202 | `GW-INFRA-0202` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #2 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0202] | Minor | Untested |
| 203 | `GW-INFRA-0203` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #3 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0203] | Minor | Untested |
| 204 | `GW-INFRA-0204` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #4 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0204] | Minor | Untested |
| 205 | `GW-INFRA-0205` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #5 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0205] | Minor | Untested |
| 206 | `GW-INFRA-0206` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #6 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0206] | Minor | Untested |
| 207 | `GW-INFRA-0207` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #7 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0207] | Minor | Untested |
| 208 | `GW-INFRA-0208` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #8 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0208] | Minor | Untested |
| 209 | `GW-INFRA-0209` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #9 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0209] | Minor | Untested |
| 210 | `GW-INFRA-0210` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #10 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0210] | Minor | Untested |
| 211 | `GW-INFRA-0211` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #11 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0211] | Minor | Untested |
| 212 | `GW-INFRA-0212` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #12 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0212] | Minor | Untested |
| 213 | `GW-INFRA-0213` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #13 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0213] | Minor | Untested |
| 214 | `GW-INFRA-0214` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #14 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0214] | Minor | Untested |
| 215 | `GW-INFRA-0215` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #15 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0215] | Minor | Untested |
| 216 | `GW-INFRA-0216` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #16 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0216] | Minor | Untested |
| 217 | `GW-INFRA-0217` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #17 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0217] | Minor | Untested |
| 218 | `GW-INFRA-0218` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #18 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0218] | Minor | Untested |
| 219 | `GW-INFRA-0219` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #19 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0219] | Minor | Untested |
| 220 | `GW-INFRA-0220` | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #20 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0220] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. GW-INFRA-0001 — SignalR Gateway Proxy — Đàm phán `POST /hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT chuyển đúng về `notification-cluster` [GW-INFRA-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0001 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Đàm phán `POST /hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT chuyển đúng về `notification-cluster` [GW-INFRA-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Đàm phán `POST /hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT chuyển đúng về `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT User 2001. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT User 2001. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `POST `/hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT User 2001`. |
| 8 | **Kết quả mong đợi** | Khớp `notification-hub-route` (`Order: -1`), trả `200 OK` chứa `connectionId`, `connectionToken` và `availableTransports` từ `notification-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. GW-INFRA-0002 — SignalR Gateway Proxy — Nâng cấp WebSocket `GET /hub/notifications?id=...&access_token=<JWT>` trả `101 Switching Protocols` xuyên qua YARP [GW-INFRA-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0002 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Nâng cấp WebSocket `GET /hub/notifications?id=...&access_token=<JWT>` trả `101 Switching Protocols` xuyên qua YARP [GW-INFRA-0002] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Nâng cấp WebSocket `GET /hub/notifications?id=...&access_token=<JWT>` trả `101 Switching Protocols` xuyên qua YARP. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Handshake WebSocket `Connection: Upgrade, Upgrade: websocket` tới `/hub/notifications?access_token=<JWT 2001>`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Handshake WebSocket `Connection: Upgrade, Upgrade: websocket` tới `/hub/notifications?access_token=<JWT 2001>`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `Handshake WebSocket `Connection: Upgrade, Upgrade: websocket` tới `/hub/notifications?access_token=<JWT 2001>``. |
| 8 | **Kết quả mong đợi** | YARP nâng cấp thành công kết nối song công `101 Switching Protocols` và giữ nguyên `?access_token=` cho Hub xác thực. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. GW-INFRA-0003 — SignalR Gateway Proxy — Truyền khung tin realtime `notificationReceived` từ `notification-cluster` xuyên qua Gateway tới trình duyệt [GW-INFRA-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0003 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Truyền khung tin realtime `notificationReceived` từ `notification-cluster` xuyên qua Gateway tới trình duyệt [GW-INFRA-0003] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Truyền khung tin realtime `notificationReceived` từ `notification-cluster` xuyên qua Gateway tới trình duyệt. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: WebSocket User 2001 đã mở qua Gateway cổng 8000. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: NotificationService phát sự kiện `notificationReceived` vào group `'2001'`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: NotificationService phát sự kiện `notificationReceived` vào group `'2001'`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: WebSocket User 2001 đã mở qua Gateway cổng 8000; Giao vận: `NotificationService phát sự kiện `notificationReceived` vào group `'2001'``. |
| 8 | **Kết quả mong đợi** | Client kết nối ở Gateway nhận tức thì JSON frame SignalR không bị trễ buffer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. GW-INFRA-0004 — SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi đàm phán `/hub/notifications/negotiate` không có JWT [GW-INFRA-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0004 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi đàm phán `/hub/notifications/negotiate` không có JWT [GW-INFRA-0004] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Từ chối `401 Unauthorized` qua Gateway khi đàm phán `/hub/notifications/negotiate` không có JWT. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/notifications/negotiate` ẩn danh. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/notifications/negotiate` ẩn danh. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `POST `/hub/notifications/negotiate` ẩn danh`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `401 Unauthorized` từ `notification-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. GW-INFRA-0005 — SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi `?access_token=` trên `/hub/notifications` đã hết hạn [GW-INFRA-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0005 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Từ chối `401 Unauthorized` qua Gateway khi `?access_token=` trên `/hub/notifications` đã hết hạn [GW-INFRA-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Từ chối `401 Unauthorized` qua Gateway khi `?access_token=` trên `/hub/notifications` đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: WebSocket upgrade `/hub/notifications?access_token=<expired_jwt>`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: WebSocket upgrade `/hub/notifications?access_token=<expired_jwt>`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `WebSocket upgrade `/hub/notifications?access_token=<expired_jwt>``. |
| 8 | **Kết quả mong đợi** | Từ chối nâng cấp WebSocket với `401 Unauthorized`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. GW-INFRA-0006 — SignalR Gateway Proxy — Đàm phán ẩn danh `POST /hub/contests/negotiate?negotiateVersion=1` thành công về `notification-cluster` [GW-INFRA-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0006 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Đàm phán ẩn danh `POST /hub/contests/negotiate?negotiateVersion=1` thành công về `notification-cluster` [GW-INFRA-0006] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Đàm phán ẩn danh `POST /hub/contests/negotiate?negotiateVersion=1` thành công về `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/contests/negotiate?negotiateVersion=1` không gửi token. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/contests/negotiate?negotiateVersion=1` không gửi token. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `POST `/hub/contests/negotiate?negotiateVersion=1` không gửi token`. |
| 8 | **Kết quả mong đợi** | Khớp `contest-hub-route` (`Order: -1`), trả `200 OK` cho phép khách vãng lai xem bảng điểm trực tiếp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. GW-INFRA-0007 — SignalR Gateway Proxy — Nâng cấp WebSocket ẩn danh `GET /hub/contests` và gọi hai chiều `JoinContestChannel(3001)` xuyên qua Gateway [GW-INFRA-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0007 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Nâng cấp WebSocket ẩn danh `GET /hub/contests` và gọi hai chiều `JoinContestChannel(3001)` xuyên qua Gateway [GW-INFRA-0007] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Nâng cấp WebSocket ẩn danh `GET /hub/contests` và gọi hai chiều `JoinContestChannel(3001)` xuyên qua Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService sẵn sàng. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Mở WebSocket `/hub/contests`, client gửi frame invoke `JoinContestChannel(3001)`, server phát `contestVoteUpdated`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Mở WebSocket `/hub/contests`, client gửi frame invoke `JoinContestChannel(3001)`, server phát `contestVoteUpdated`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService sẵn sàng; Giao vận: `Mở WebSocket `/hub/contests`, client gửi frame invoke `JoinContestChannel(3001)`, server phát `contestVoteUpdated``. |
| 8 | **Kết quả mong đợi** | Frame chiều lên (client->hub) và chiều xuống (hub->client) đi xuyên qua YARP WebSocket proxy trọn vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. GW-INFRA-0008 — SignalR Gateway Proxy — Gọi `LeaveContestChannel(3001)` qua kết nối WebSocket Gateway ngừng nhận tin bình chọn tức thì [GW-INFRA-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0008 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Gọi `LeaveContestChannel(3001)` qua kết nối WebSocket Gateway ngừng nhận tin bình chọn tức thì [GW-INFRA-0008] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Gọi `LeaveContestChannel(3001)` qua kết nối WebSocket Gateway ngừng nhận tin bình chọn tức thì. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client đang join `contest:3001` qua Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Invoke `LeaveContestChannel(3001)` rồi phát vote mới. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Invoke `LeaveContestChannel(3001)` rồi phát vote mới. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client đang join `contest:3001` qua Gateway; Giao vận: `Invoke `LeaveContestChannel(3001)` rồi phát vote mới`. |
| 8 | **Kết quả mong đợi** | YARP truyền lệnh rời nhóm chính xác, client nhận 0 tin mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. GW-INFRA-0009 — SignalR Gateway Proxy — Định tuyến fallback `signalr-route` (`Order: 0`): `/hub/legacy-chat/negotiate` đi về `backend-cluster`, KHÔNG vào `notification-cluster` [GW-INFRA-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0009 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Định tuyến fallback `signalr-route` (`Order: 0`): `/hub/legacy-chat/negotiate` đi về `backend-cluster`, KHÔNG vào `notification-cluster` [GW-INFRA-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Định tuyến fallback `signalr-route` (`Order: 0`): `/hub/legacy-chat/negotiate` đi về `backend-cluster`, KHÔNG vào `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Bật cả `backend-cluster` và `notification-cluster`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/legacy-chat/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/legacy-chat/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bật cả `backend-cluster` và `notification-cluster`; Giao vận: `POST `/hub/legacy-chat/negotiate``. |
| 8 | **Kết quả mong đợi** | Vì không khớp `/hub/notifications` hay `/hub/contests`, YARP chuyển về `backend-cluster:5000` đúng cấu hình `signalr-route`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. GW-INFRA-0010 — SignalR Gateway Proxy — Exact root `/hub/notifications` (không có subpath) khớp `notification-hub-root-route` (`Order: -2`) cho kết nối WebSocket trực tiếp `skipNegotiation: true` [GW-INFRA-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0010 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Exact root `/hub/notifications` (không có subpath) khớp `notification-hub-root-route` (`Order: -2`) cho kết nối WebSocket trực tiếp `skipNegotiation: true` [GW-INFRA-0010] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Exact root `/hub/notifications` (không có subpath) khớp `notification-hub-root-route` (`Order: -2`) cho kết nối WebSocket trực tiếp `skipNegotiation: true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client SignalR cấu hình `skipNegotiation: true, transport: WebSockets`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: GET `/hub/notifications?access_token=<JWT>` (WebSocket upgrade trực tiếp tại root). 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: GET `/hub/notifications?access_token=<JWT>` (WebSocket upgrade trực tiếp tại root). 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client SignalR cấu hình `skipNegotiation: true, transport: WebSockets`; Giao vận: `GET `/hub/notifications?access_token=<JWT>` (WebSocket upgrade trực tiếp tại root)`. |
| 8 | **Kết quả mong đợi** | Khớp `notification-hub-root-route` (`Order: -2`) -> nâng cấp `101` thẳng vào `notification-cluster`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. GW-INFRA-0011 — SignalR Gateway Proxy — Exact root `/hub/contests` với `skipNegotiation: true` khớp `contest-hub-root-route` (`Order: -2`) [GW-INFRA-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0011 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Exact root `/hub/contests` với `skipNegotiation: true` khớp `contest-hub-root-route` (`Order: -2`) [GW-INFRA-0011] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Exact root `/hub/contests` với `skipNegotiation: true` khớp `contest-hub-root-route` (`Order: -2`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client SignalR `skipNegotiation: true` ẩn danh. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: GET `/hub/contests` (WebSocket upgrade tại root). 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: GET `/hub/contests` (WebSocket upgrade tại root). 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client SignalR `skipNegotiation: true` ẩn danh; Giao vận: `GET `/hub/contests` (WebSocket upgrade tại root)`. |
| 8 | **Kết quả mong đợi** | Khớp `contest-hub-root-route` (`Order: -2`) -> nâng cấp `101` thẳng vào `notification-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. GW-INFRA-0012 — SignalR Gateway Proxy — Fallback transport Server-Sent Events (SSE) trên `/hub/notifications` hoạt động không bị YARP nén hay gom đệm (buffering) [GW-INFRA-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0012 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Fallback transport Server-Sent Events (SSE) trên `/hub/notifications` hoạt động không bị YARP nén hay gom đệm (buffering) [GW-INFRA-0012] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Fallback transport Server-Sent Events (SSE) trên `/hub/notifications` hoạt động không bị YARP nén hay gom đệm (buffering). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client yêu cầu `Accept: text/event-stream` tới `/hub/notifications?id=...`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Server đẩy 3 sự kiện SSE liên tiếp cách nhau 100ms. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Server đẩy 3 sự kiện SSE liên tiếp cách nhau 100ms. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client yêu cầu `Accept: text/event-stream` tới `/hub/notifications?id=...`; Giao vận: `Server đẩy 3 sự kiện SSE liên tiếp cách nhau 100ms`. |
| 8 | **Kết quả mong đợi** | YARP flush từng chunk `data: ...` ngay lập tức về client mà không giữ buffer tới khi đóng stream. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. GW-INFRA-0013 — SignalR Gateway Proxy — Fallback transport Long Polling trên `/hub/contests` giữ kết nối chờ và trả dữ liệu đúng chuẩn [GW-INFRA-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0013 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Fallback transport Long Polling trên `/hub/contests` giữ kết nối chờ và trả dữ liệu đúng chuẩn [GW-INFRA-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Fallback transport Long Polling trên `/hub/contests` giữ kết nối chờ và trả dữ liệu đúng chuẩn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client dùng Long Polling `GET /hub/contests?id=...`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Server phát 1 sự kiện vote sau 2 giây. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Server phát 1 sự kiện vote sau 2 giây. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client dùng Long Polling `GET /hub/contests?id=...`; Giao vận: `Server phát 1 sự kiện vote sau 2 giây`. |
| 8 | **Kết quả mong đợi** | Gateway giữ request Long Polling mở ổn định và trả `200 OK` ngay khi có dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. GW-INFRA-0014 — SignalR Gateway Proxy — Fallback transport Long Polling gửi lệnh `DELETE /hub/notifications?id=...` khi ngắt kết nối được forward đầy đủ [GW-INFRA-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0014 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Fallback transport Long Polling gửi lệnh `DELETE /hub/notifications?id=...` khi ngắt kết nối được forward đầy đủ [GW-INFRA-0014] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Fallback transport Long Polling gửi lệnh `DELETE /hub/notifications?id=...` khi ngắt kết nối được forward đầy đủ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Phiên Long Polling đang mở. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Client gửi `DELETE /hub/notifications?id=conn-1`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Client gửi `DELETE /hub/notifications?id=conn-1`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Phiên Long Polling đang mở; Giao vận: `Client gửi `DELETE /hub/notifications?id=conn-1``. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận đúng lệnh `DELETE` để giải phóng tài nguyên phiên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. GW-INFRA-0015 — SignalR Gateway Proxy — CORS kèm Credentials trên SignalR negotiate từ `http://localhost:3000` [GW-INFRA-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0015 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — CORS kèm Credentials trên SignalR negotiate từ `http://localhost:3000` [GW-INFRA-0015] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: CORS kèm Credentials trên SignalR negotiate từ `http://localhost:3000`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Origin: `http://localhost:3000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/notifications/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/notifications/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Origin: `http://localhost:3000`; Giao vận: `POST `/hub/notifications/negotiate``. |
| 8 | **Kết quả mong đợi** | Phản hồi có `Access-Control-Allow-Origin: http://localhost:3000` và `Access-Control-Allow-Credentials: true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. GW-INFRA-0016 — SignalR Gateway Proxy — Chặn CORS trên SignalR negotiate từ origin lạ `https://evil.example.test` [GW-INFRA-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0016 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Chặn CORS trên SignalR negotiate từ origin lạ `https://evil.example.test` [GW-INFRA-0016] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Chặn CORS trên SignalR negotiate từ origin lạ `https://evil.example.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Origin: `https://evil.example.test`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: OPTIONS `/hub/notifications/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: OPTIONS `/hub/notifications/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Origin: `https://evil.example.test`; Giao vận: `OPTIONS `/hub/notifications/negotiate``. |
| 8 | **Kết quả mong đợi** | Không có `Access-Control-Allow-Origin`, chặn trang độc hại mở kết nối SignalR mượn phiên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. GW-INFRA-0017 — SignalR Gateway Proxy — Khi `notification-cluster` bị dừng, gọi `POST /hub/notifications/negotiate` trả `502 Bad Gateway` rõ ràng để SignalR client kích hoạt `withAutomaticReconnect` [GW-INFRA-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0017 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Khi `notification-cluster` bị dừng, gọi `POST /hub/notifications/negotiate` trả `502 Bad Gateway` rõ ràng để SignalR client kích hoạt `withAutomaticReconnect` [GW-INFRA-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Khi `notification-cluster` bị dừng, gọi `POST /hub/notifications/negotiate` trả `502 Bad Gateway` rõ ràng để SignalR client kích hoạt `withAutomaticReconnect`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng `notification-cluster`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/notifications/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/notifications/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Dừng `notification-cluster`; Giao vận: `POST `/hub/notifications/negotiate``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` ngay, không treo vô hạn, giúp client chuyển sang chu kỳ retry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. GW-INFRA-0018 — SignalR Gateway Proxy — Khi `notification-cluster` khởi động lại giữa lúc WebSocket đang mở, YARP đóng frame WebSocket sạch để client phát hiện `onclose` và tự kết nối lại [GW-INFRA-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0018 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Khi `notification-cluster` khởi động lại giữa lúc WebSocket đang mở, YARP đóng frame WebSocket sạch để client phát hiện `onclose` và tự kết nối lại [GW-INFRA-0018] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Khi `notification-cluster` khởi động lại giữa lúc WebSocket đang mở, YARP đóng frame WebSocket sạch để client phát hiện `onclose` và tự kết nối lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: WebSocket đang mở -> dừng `notification-cluster` -> bật lại `notification-cluster`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Client thực hiện reconnect qua Gateway. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Client thực hiện reconnect qua Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: WebSocket đang mở -> dừng `notification-cluster` -> bật lại `notification-cluster`; Giao vận: `Client thực hiện reconnect qua Gateway`. |
| 8 | **Kết quả mong đợi** | Client nhận sự kiện đóng socket ngay khi upstream sập và kết nối lại thành công khi upstream sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. GW-INFRA-0019 — SignalR Gateway Proxy — Khi trình duyệt đóng tab đột ngột, YARP chuyển tiếp tín hiệu đóng WebSocket xuống `notification-cluster` để dọn `ConnectionId` khỏi group [GW-INFRA-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0019 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Khi trình duyệt đóng tab đột ngột, YARP chuyển tiếp tín hiệu đóng WebSocket xuống `notification-cluster` để dọn `ConnectionId` khỏi group [GW-INFRA-0019] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Khi trình duyệt đóng tab đột ngột, YARP chuyển tiếp tín hiệu đóng WebSocket xuống `notification-cluster` để dọn `ConnectionId` khỏi group. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client mở WebSocket `/hub/notifications` -> đóng socket phía client. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Kiểm tra `OnDisconnectedAsync` tại `notification-cluster`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Kiểm tra `OnDisconnectedAsync` tại `notification-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Client mở WebSocket `/hub/notifications` -> đóng socket phía client; Giao vận: `Kiểm tra `OnDisconnectedAsync` tại `notification-cluster``. |
| 8 | **Kết quả mong đợi** | `NotificationsHub` nhận tín hiệu disconnect ngay lập tức, không rò rỉ connection ma. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. GW-INFRA-0020 — SignalR Gateway Proxy — Duy trì gói tin Ping/KeepAlive định kỳ của SignalR hai chiều qua Gateway trong phiên mở dài [GW-INFRA-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0020 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Duy trì gói tin Ping/KeepAlive định kỳ của SignalR hai chiều qua Gateway trong phiên mở dài [GW-INFRA-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Duy trì gói tin Ping/KeepAlive định kỳ của SignalR hai chiều qua Gateway trong phiên mở dài. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Giữ kết nối WebSocket không có thông báo nghiệp vụ mới qua nhiều chu kỳ keep-alive. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo dõi frame type `6` (`{"type":6}`). 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Theo dõi frame type `6` (`{"type":6}`). 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Giữ kết nối WebSocket không có thông báo nghiệp vụ mới qua nhiều chu kỳ keep-alive; Giao vận: `Theo dõi frame type `6` (`{"type":6}`)`. |
| 8 | **Kết quả mong đợi** | Các gói ping/pong SignalR đi qua YARP thông suốt, không bị đóng nhầm do idle. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. GW-INFRA-0021 — SignalR Gateway Proxy — Hỗ trợ đồng thời 50 kết nối WebSocket song song qua Gateway vào `/hub/contests` mà không nghẽn thread [GW-INFRA-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0021 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Hỗ trợ đồng thời 50 kết nối WebSocket song song qua Gateway vào `/hub/contests` mà không nghẽn thread [GW-INFRA-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Hỗ trợ đồng thời 50 kết nối WebSocket song song qua Gateway vào `/hub/contests` mà không nghẽn thread. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Mở đồng thời 50 WebSocket viewers tới `/hub/contests`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Phát 1 sự kiện `contestVoteUpdated`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Phát 1 sự kiện `contestVoteUpdated`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Mở đồng thời 50 WebSocket viewers tới `/hub/contests`; Giao vận: `Phát 1 sự kiện `contestVoteUpdated``. |
| 8 | **Kết quả mong đợi** | Cả 50 kết nối qua Gateway đều nhận đủ bản tin cập nhật phiếu bầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. GW-INFRA-0022 — SignalR Gateway Proxy — Đồng thời 1 user mở cả `/hub/notifications` (đã xác thực) lẫn `/hub/contests` (xem cuộc thi) qua cùng cổng Gateway 8000 [GW-INFRA-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0022 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Đồng thời 1 user mở cả `/hub/notifications` (đã xác thực) lẫn `/hub/contests` (xem cuộc thi) qua cùng cổng Gateway 8000 [GW-INFRA-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Đồng thời 1 user mở cả `/hub/notifications` (đã xác thực) lẫn `/hub/contests` (xem cuộc thi) qua cùng cổng Gateway 8000. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Trình duyệt mở song song 2 WebSocket trên 2 đường dẫn hub. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Phát 1 thông báo cá nhân và 1 lượt vote cuộc thi. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Phát 1 thông báo cá nhân và 1 lượt vote cuộc thi. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Trình duyệt mở song song 2 WebSocket trên 2 đường dẫn hub; Giao vận: `Phát 1 thông báo cá nhân và 1 lượt vote cuộc thi`. |
| 8 | **Kết quả mong đợi** | Mỗi socket nhận đúng kênh sự kiện của mình, không nhiễu chéo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. GW-INFRA-0023 — SignalR Gateway Proxy — Truyền khung dữ liệu UTF-8 tiếng Việt dài và emoji qua WebSocket proxy không lỗi phân mảnh frame [GW-INFRA-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0023 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Truyền khung dữ liệu UTF-8 tiếng Việt dài và emoji qua WebSocket proxy không lỗi phân mảnh frame [GW-INFRA-0023] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Truyền khung dữ liệu UTF-8 tiếng Việt dài và emoji qua WebSocket proxy không lỗi phân mảnh frame. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Thông báo có `Message` dài 1000 ký tự tiếng Việt + emoji. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Đẩy qua `/hub/notifications`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Đẩy qua `/hub/notifications`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Thông báo có `Message` dài 1000 ký tự tiếng Việt + emoji; Giao vận: `Đẩy qua `/hub/notifications``. |
| 8 | **Kết quả mong đợi** | Client ghép frame WebSocket nhận JSON nguyên vẹn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. GW-INFRA-0024 — SignalR Gateway Proxy — Va chạm đường dẫn `/hub/notifications-v2/negotiate` không lọt vào `notification-cluster` mà rơi về `backend-cluster` [GW-INFRA-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0024 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Va chạm đường dẫn `/hub/notifications-v2/negotiate` không lọt vào `notification-cluster` mà rơi về `backend-cluster` [GW-INFRA-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Va chạm đường dẫn `/hub/notifications-v2/negotiate` không lọt vào `notification-cluster` mà rơi về `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Bật spy cả 2 cluster. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/notifications-v2/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/notifications-v2/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bật spy cả 2 cluster; Giao vận: `POST `/hub/notifications-v2/negotiate``. |
| 8 | **Kết quả mong đợi** | Ranh giới segment bảo vệ `/hub/notifications`, chuyển `/hub/notifications-v2/...` về `signalr-route` (`backend-cluster`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. GW-INFRA-0025 — SignalR Gateway Proxy — Va chạm đường dẫn `/hub/contests-archive/negotiate` rơi về `backend-cluster` [GW-INFRA-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0025 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Va chạm đường dẫn `/hub/contests-archive/negotiate` rơi về `backend-cluster` [GW-INFRA-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Va chạm đường dẫn `/hub/contests-archive/negotiate` rơi về `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Bật spy cả 2 cluster. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/contests-archive/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/contests-archive/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bật spy cả 2 cluster; Giao vận: `POST `/hub/contests-archive/negotiate``. |
| 8 | **Kết quả mong đợi** | Rơi về `signalr-route` (`backend-cluster`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. GW-INFRA-0026 — SignalR Gateway Proxy — Gửi HTTP thường `GET /hub/notifications` không kèm header `Upgrade: websocket` [GW-INFRA-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0026 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Gửi HTTP thường `GET /hub/notifications` không kèm header `Upgrade: websocket` [GW-INFRA-0026] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Gửi HTTP thường `GET /hub/notifications` không kèm header `Upgrade: websocket`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi GET thông thường không phải WebSocket handshake. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: GET `/hub/notifications`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: GET `/hub/notifications`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gửi GET thông thường không phải WebSocket handshake; Giao vận: `GET `/hub/notifications``. |
| 8 | **Kết quả mong đợi** | Forward sang `notification-cluster` và trả đúng phản hồi SignalR (`Connection ID required` / `400` hoặc `401`) mà không crash Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. GW-INFRA-0027 — SignalR Gateway Proxy — Header `Sec-WebSocket-Protocol` (nếu client đàm phán subprotocol) được YARP bảo toàn hai chiều [GW-INFRA-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0027 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Header `Sec-WebSocket-Protocol` (nếu client đàm phán subprotocol) được YARP bảo toàn hai chiều [GW-INFRA-0027] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Header `Sec-WebSocket-Protocol` (nếu client đàm phán subprotocol) được YARP bảo toàn hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Handshake WebSocket kèm `Sec-WebSocket-Protocol`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: GET `/hub/contests`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: GET `/hub/contests`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Handshake WebSocket kèm `Sec-WebSocket-Protocol`; Giao vận: `GET `/hub/contests``. |
| 8 | **Kết quả mong đợi** | Header đàm phán WebSocket được chuyển tiếp chuẩn RFC 6455. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. GW-INFRA-0028 — SignalR Gateway Proxy — Không ghi chuỗi `?access_token=<jwt>` nhạy cảm ra log lỗi công khai khi kết nối upstream thất bại [GW-INFRA-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0028 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Không ghi chuỗi `?access_token=<jwt>` nhạy cảm ra log lỗi công khai khi kết nối upstream thất bại [GW-INFRA-0028] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Không ghi chuỗi `?access_token=<jwt>` nhạy cảm ra log lỗi công khai khi kết nối upstream thất bại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng `notification-cluster`; gửi `GET /hub/notifications?access_token=SECRET_JWT_SENTINEL`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Kiểm tra response body 502 trả về client. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Kiểm tra response body 502 trả về client. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Dừng `notification-cluster`; gửi `GET /hub/notifications?access_token=SECRET_JWT_SENTINEL`; Giao vận: `Kiểm tra response body 502 trả về client`. |
| 8 | **Kết quả mong đợi** | Body lỗi 502 hoàn toàn không phản chiếu lại chuỗi `SECRET_JWT_SENTINEL`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. GW-INFRA-0029 — SignalR Gateway Proxy — Đàm phán SignalR từ Vite Dev Server `http://localhost:5173` qua Gateway [GW-INFRA-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0029 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Đàm phán SignalR từ Vite Dev Server `http://localhost:5173` qua Gateway [GW-INFRA-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Đàm phán SignalR từ Vite Dev Server `http://localhost:5173` qua Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Origin: `http://localhost:5173`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/contests/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/contests/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Origin: `http://localhost:5173`; Giao vận: `POST `/hub/contests/negotiate``. |
| 8 | **Kết quả mong đợi** | Trả 200 OK kèm đầy đủ CORS credentials cho môi trường phát triển frontend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. GW-INFRA-0030 — SignalR Gateway Proxy — Đàm phán SignalR qua IPv6 loopback `[::1]:8000` trên môi trường local [GW-INFRA-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0030 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Đàm phán SignalR qua IPv6 loopback `[::1]:8000` trên môi trường local [GW-INFRA-0030] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Đàm phán SignalR qua IPv6 loopback `[::1]:8000` trên môi trường local. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gọi tới `http://[::1]:8000/hub/contests/negotiate`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: POST `/hub/contests/negotiate`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: POST `/hub/contests/negotiate`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gọi tới `http://[::1]:8000/hub/contests/negotiate`; Giao vận: `POST `/hub/contests/negotiate``. |
| 8 | **Kết quả mong đợi** | YARP forward sang upstream thành công không phụ thuộc phiên bản IP của phía client. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. GW-INFRA-0031 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0031 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0031] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. GW-INFRA-0032 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0032 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0032] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [WebSockets] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. GW-INFRA-0033 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0033 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0033] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [WebSockets] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/notifications` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/notifications` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/notifications` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. GW-INFRA-0034 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0034 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0034] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [WebSockets] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/notifications` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/notifications` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/notifications` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. GW-INFRA-0035 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0035 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0035] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/notifications` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/notifications` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `WebSockets` trên `/hub/notifications` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. GW-INFRA-0036 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0036 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0036] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. GW-INFRA-0037 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0037 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. GW-INFRA-0038 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0038 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0038] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/notifications` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/notifications` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/notifications` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. GW-INFRA-0039 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0039 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0039] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/notifications` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/notifications` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/notifications` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. GW-INFRA-0040 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0040 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0040] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `ServerSentEvents` trên `/hub/notifications` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. GW-INFRA-0041 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0041 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. GW-INFRA-0042 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0042 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0042] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [LongPolling] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. GW-INFRA-0043 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0043 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0043] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [LongPolling] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/notifications` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/notifications` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/notifications` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. GW-INFRA-0044 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0044 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [LongPolling] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/notifications` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/notifications` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/notifications` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. GW-INFRA-0045 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0045 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/notifications` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/notifications` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `LongPolling` trên `/hub/notifications` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. GW-INFRA-0046 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0046 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. GW-INFRA-0047 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0047 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0047] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `NotificationsHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. GW-INFRA-0048 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0048 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/notifications` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/notifications` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/notifications` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. GW-INFRA-0049 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0049 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/notifications` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/notifications` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/notifications` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. GW-INFRA-0050 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0050 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0050] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/notifications` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `NegotiateV1` trên `/hub/notifications` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. GW-INFRA-0051 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0051 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0051] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/notifications` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. GW-INFRA-0052 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0052 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/notifications` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. GW-INFRA-0053 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0053 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/notifications` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. GW-INFRA-0054 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0054 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0054] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/notifications` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/notifications` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/notifications` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp tới `notification-cluster` và bị từ chối `401 Unauthorized` đúng quy tắc `[Authorize]` của `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. GW-INFRA-0055 — SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0055 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `NotificationsHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/notifications` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. GW-INFRA-0056 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0056 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream khỏe [GW-INFRA-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. GW-INFRA-0057 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0057 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. GW-INFRA-0058 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0058 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/contests` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/contests` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/contests` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. GW-INFRA-0059 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0059 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — JWT hết hạn + Upstream khỏe [GW-INFRA-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [WebSockets] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/contests` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/contests` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `WebSockets` trên `/hub/contests` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Giao thức `WebSockets` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. GW-INFRA-0060 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0060 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [WebSockets] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `WebSockets` trên `/hub/contests` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `WebSockets` trên `/hub/contests` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `WebSockets` trên `/hub/contests` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. GW-INFRA-0061 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0061 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe [GW-INFRA-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. GW-INFRA-0062 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0062 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. GW-INFRA-0063 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0063 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/contests` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/contests` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/contests` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. GW-INFRA-0064 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0064 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe [GW-INFRA-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/contests` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/contests` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `ServerSentEvents` trên `/hub/contests` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Giao thức `ServerSentEvents` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. GW-INFRA-0065 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0065 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [ServerSentEvents] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `ServerSentEvents` trên `/hub/contests` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `ServerSentEvents` trên `/hub/contests` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. GW-INFRA-0066 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0066 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream khỏe [GW-INFRA-0066] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. GW-INFRA-0067 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0067 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0067] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. GW-INFRA-0068 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0068 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/contests` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/contests` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/contests` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. GW-INFRA-0069 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0069 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — JWT hết hạn + Upstream khỏe [GW-INFRA-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [LongPolling] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/contests` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/contests` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `LongPolling` trên `/hub/contests` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Giao thức `LongPolling` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. GW-INFRA-0070 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0070 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [LongPolling] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `LongPolling` trên `/hub/contests` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `LongPolling` trên `/hub/contests` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `LongPolling` trên `/hub/contests` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. GW-INFRA-0071 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0071 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe [GW-INFRA-0071] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. GW-INFRA-0072 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0072 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. GW-INFRA-0073 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0073 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/contests` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/contests` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/contests` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. GW-INFRA-0074 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0074 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe [GW-INFRA-0074] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/contests` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/contests` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `NegotiateV1` trên `/hub/contests` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Giao thức `NegotiateV1` trên `ContestLiveHub` đi xuyên qua Gateway tới `notification-cluster` thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. GW-INFRA-0075 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0075 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [NegotiateV1] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `NegotiateV1` trên `/hub/contests` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `NegotiateV1` trên `/hub/contests` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `NegotiateV1` trên `/hub/contests` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. GW-INFRA-0076 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0076 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe [GW-INFRA-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/contests` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. GW-INFRA-0077 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0077 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe [GW-INFRA-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Admin hợp lệ + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer / access_token JWT Admin 9001``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/contests` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. GW-INFRA-0078 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0078 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe [GW-INFRA-0078] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Guest ẩn danh + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/contests` với `Không gửi JWT`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/contests` với `Không gửi JWT`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/contests` với `Không gửi JWT``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/contests` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. GW-INFRA-0079 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0079 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe [GW-INFRA-0079] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — JWT hết hạn + Upstream khỏe. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService healthy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/contests` với `JWT exp < UtcNow`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/contests` với `JWT exp < UtcNow`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService healthy; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/contests` với `JWT exp < UtcNow``. |
| 8 | **Kết quả mong đợi** | Kết nối trực tiếp WebSocket tại root `/hub/contests` (`Order: -2`) sang `notification-cluster` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. GW-INFRA-0080 — SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0080 |
| 3 | **Tên kiểm thử** | SignalR Gateway Proxy — Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502) [GW-INFRA-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh chuyển tiếp kết nối thời gian thực SignalR qua YARP Reverse Proxy: Ma trận vận chuyển `ContestLiveHub` [SkipNegotiationWS] — Member hợp lệ + Upstream bảo trì (502). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: NotificationService stopped. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer JWT Member 2001`. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer JWT Member 2001`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 101/200/401/502 và luồng frame trên `notification-cluster` / `backend-cluster`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: NotificationService stopped; Giao vận: `Transport `SkipNegotiationWS` trên `/hub/contests` với `Bearer JWT Member 2001``. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` có kiểm soát khi `notification-cluster` ngừng hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (notification-hub-route, contest-hub-route, signalr-route); gateway/Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. GW-INFRA-0081 — Swagger Proxy & Gateway Health — `GET /health` trả `200 OK` kèm chuỗi `'Healthy'` trực tiếp từ Gateway [GW-INFRA-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0081 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /health` trả `200 OK` kèm chuỗi `'Healthy'` trực tiếp từ Gateway [GW-INFRA-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /health` trả `200 OK` kèm chuỗi `'Healthy'` trực tiếp từ Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway đang chạy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway đang chạy; Request: `GET `/health``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK, `Content-Type: text/plain`, body `'Healthy'`, thời gian phản hồi nhanh, 0 lệnh gọi sang upstream. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. GW-INFRA-0082 — Swagger Proxy & Gateway Health — `HEAD /health` (khớp lệnh Docker healthcheck `wget --spider http://localhost:8000/health`) trả `200 OK` [GW-INFRA-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0082 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `HEAD /health` (khớp lệnh Docker healthcheck `wget --spider http://localhost:8000/health`) trả `200 OK` [GW-INFRA-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `HEAD /health` (khớp lệnh Docker healthcheck `wget --spider http://localhost:8000/health`) trả `200 OK`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway đang chạy trong container. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `HEAD /health` qua Gateway kèm dữ liệu/header: HEAD `/health`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway đang chạy trong container; Request: `HEAD `/health``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK không lỗi, đảm bảo container `jamesthew-gateway` luôn giữ trạng thái `healthy` trong Docker Compose. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. GW-INFRA-0083 — Swagger Proxy & Gateway Health — `GET /health` của Gateway VẪN trả `200 Healthy` ngay cả khi toàn bộ 8 upstream clusters đều đang dừng [GW-INFRA-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0083 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /health` của Gateway VẪN trả `200 Healthy` ngay cả khi toàn bộ 8 upstream clusters đều đang dừng [GW-INFRA-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /health` của Gateway VẪN trả `200 Healthy` ngay cả khi toàn bộ 8 upstream clusters đều đang dừng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng cả 8 upstream stubs. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Dừng cả 8 upstream stubs; Request: `GET `/health``. |
| 8 | **Kết quả mong đợi** | `builder.Services.AddHealthChecks()` chỉ kiểm tra liveness của chính tiến trình Gateway nên vẫn trả `200 Healthy` (tránh vòng lặp restart dây chuyền ở tầng ingress!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. GW-INFRA-0084 — Swagger Proxy & Gateway Health — `GET /health` không yêu cầu JWT và bỏ qua token hỏng nếu người gọi vô tình đính kèm [GW-INFRA-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0084 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /health` không yêu cầu JWT và bỏ qua token hỏng nếu người gọi vô tình đính kèm [GW-INFRA-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /health` không yêu cầu JWT và bỏ qua token hỏng nếu người gọi vô tình đính kèm. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway đang chạy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` kèm `Authorization: Bearer broken-jwt`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway đang chạy; Request: `GET `/health` kèm `Authorization: Bearer broken-jwt``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK `'Healthy'` vì `MapHealthChecks` nằm trước `GatewayTokenPropagationMiddleware`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. GW-INFRA-0085 — Swagger Proxy & Gateway Health — `GET /health` hỗ trợ tham số query `?probe=k8s` mà không bị rơi sang YARP proxy [GW-INFRA-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0085 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /health` hỗ trợ tham số query `?probe=k8s` mà không bị rơi sang YARP proxy [GW-INFRA-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /health` hỗ trợ tham số query `?probe=k8s` mà không bị rơi sang YARP proxy. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway đang chạy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health?probe=k8s`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway đang chạy; Request: `GET `/health?probe=k8s``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK `'Healthy'` tại Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. GW-INFRA-0086 — Swagger Proxy & Gateway Health — `GET /health` đặt header chống lưu đệm (`Cache-Control: no-store, no-cache`) mặc định của ASP.NET HealthChecks [GW-INFRA-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0086 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /health` đặt header chống lưu đệm (`Cache-Control: no-store, no-cache`) mặc định của ASP.NET HealthChecks [GW-INFRA-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /health` đặt header chống lưu đệm (`Cache-Control: no-store, no-cache`) mặc định của ASP.NET HealthChecks. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway đang chạy. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` (kiểm chứng header `Cache-Control` & `Pragma`). 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway đang chạy; Request: `GET `/health` (kiểm chứng header `Cache-Control` & `Pragma`)`. |
| 8 | **Kết quả mong đợi** | Header phản hồi ngăn proxy trung gian cache trạng thái sức khỏe cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. GW-INFRA-0087 — Swagger Proxy & Gateway Health — Tải cao 100 request `GET /health` đồng thời không ảnh hưởng độ trễ định tuyến API nghiệp vụ [GW-INFRA-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0087 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Tải cao 100 request `GET /health` đồng thời không ảnh hưởng độ trễ định tuyến API nghiệp vụ [GW-INFRA-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Tải cao 100 request `GET /health` đồng thời không ảnh hưởng độ trễ định tuyến API nghiệp vụ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Bắn 100 `/health` song song với `GET /api/recipes`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bắn 100 `/health` song song với `GET /api/recipes`; Request: `GET `/health``. |
| 8 | **Kết quả mong đợi** | Tất cả trả `200 OK` ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. GW-INFRA-0088 — Swagger Proxy & Gateway Health — `GET /swagger/index.html` chuyển tiếp chính xác về `backend-cluster` qua `swagger-route` [GW-INFRA-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0088 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /swagger/index.html` chuyển tiếp chính xác về `backend-cluster` qua `swagger-route` [GW-INFRA-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /swagger/index.html` chuyển tiếp chính xác về `backend-cluster` qua `swagger-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` bật Swagger UI. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` bật Swagger UI; Request: `GET `/swagger/index.html``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK trả trang HTML Swagger UI từ `backend-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. GW-INFRA-0089 — Swagger Proxy & Gateway Health — `GET /swagger/v1/swagger.json` chuyển tiếp về `backend-cluster` trả tài liệu đặc tả OpenAPI JSON đầy đủ [GW-INFRA-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0089 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /swagger/v1/swagger.json` chuyển tiếp về `backend-cluster` trả tài liệu đặc tả OpenAPI JSON đầy đủ [GW-INFRA-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /swagger/v1/swagger.json` chuyển tiếp về `backend-cluster` trả tài liệu đặc tả OpenAPI JSON đầy đủ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` xuất JSON OpenAPI. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` xuất JSON OpenAPI; Request: `GET `/swagger/v1/swagger.json``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK, `Content-Type: application/json`, tài liệu JSON không bị hỏng cấu trúc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. GW-INFRA-0090 — Swagger Proxy & Gateway Health — `GET /swagger/swagger-ui.css` và `/swagger/swagger-ui-bundle.js` tải đầy đủ tài nguyên tĩnh qua Gateway [GW-INFRA-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0090 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /swagger/swagger-ui.css` và `/swagger/swagger-ui-bundle.js` tải đầy đủ tài nguyên tĩnh qua Gateway [GW-INFRA-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /swagger/swagger-ui.css` và `/swagger/swagger-ui-bundle.js` tải đầy đủ tài nguyên tĩnh qua Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` bật Swagger. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/swagger-ui-bundle.js`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` bật Swagger; Request: `GET `/swagger/swagger-ui-bundle.js``. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK với đúng MIME type `text/css` / `application/javascript`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. GW-INFRA-0091 — Swagger Proxy & Gateway Health — `GET /swagger` (không có dấu `/` cuối) khớp `swagger-route` và bảo toàn phản hồi redirect `301/302` tới `swagger/index.html` [GW-INFRA-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0091 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — `GET /swagger` (không có dấu `/` cuối) khớp `swagger-route` và bảo toàn phản hồi redirect `301/302` tới `swagger/index.html` [GW-INFRA-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: `GET /swagger` (không có dấu `/` cuối) khớp `swagger-route` và bảo toàn phản hồi redirect `301/302` tới `swagger/index.html`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả `301 Moved Permanently` `Location: index.html`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` trả `301 Moved Permanently` `Location: index.html`; Request: `GET `/swagger``. |
| 8 | **Kết quả mong đợi** | Gateway trả nguyên trạng mã redirect và `Location` để trình duyệt mở được giao diện Swagger. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. GW-INFRA-0092 — Swagger Proxy & Gateway Health — Khi `backend-cluster` ở chế độ Production tắt Swagger (trả `404`), Gateway trả đúng `404 Not Found` không tự phơi bày schema [GW-INFRA-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0092 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Khi `backend-cluster` ở chế độ Production tắt Swagger (trả `404`), Gateway trả đúng `404 Not Found` không tự phơi bày schema [GW-INFRA-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Khi `backend-cluster` ở chế độ Production tắt Swagger (trả `404`), Gateway trả đúng `404 Not Found` không tự phơi bày schema. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 404 cho `/swagger/*`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` trả 404 cho `/swagger/*`; Request: `GET `/swagger/v1/swagger.json``. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 404 Not Found. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. GW-INFRA-0093 — Swagger Proxy & Gateway Health — Khi `backend-cluster` ngừng hoạt động, gọi `/swagger/index.html` trả `502 Bad Gateway` an toàn [GW-INFRA-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0093 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Khi `backend-cluster` ngừng hoạt động, gọi `/swagger/index.html` trả `502 Bad Gateway` an toàn [GW-INFRA-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Khi `backend-cluster` ngừng hoạt động, gọi `/swagger/index.html` trả `502 Bad Gateway` an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng `backend-cluster`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Dừng `backend-cluster`; Request: `GET `/swagger/index.html``. |
| 8 | **Kết quả mong đợi** | HTTP 502 Bad Gateway, không lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. GW-INFRA-0094 — Swagger Proxy & Gateway Health — Đường dẫn `/api/swagger` (dưới `/api`) đi vào `api-route` chứ không vào `swagger-route` (cả hai cùng về `backend-cluster` đúng path) [GW-INFRA-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0094 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Đường dẫn `/api/swagger` (dưới `/api`) đi vào `api-route` chứ không vào `swagger-route` (cả hai cùng về `backend-cluster` đúng path) [GW-INFRA-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Đường dẫn `/api/swagger` (dưới `/api`) đi vào `api-route` chứ không vào `swagger-route` (cả hai cùng về `backend-cluster` đúng path). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` spy bật. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/api/swagger`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: `backend-cluster` spy bật; Request: `GET `/api/swagger``. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận đúng path `/api/swagger`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. GW-INFRA-0095 — Swagger Proxy & Gateway Health — Gửi JWT Admin khi thử nghiệm nút 'Authorize / Try it out' từ giao diện Swagger qua Gateway xuống các microservice khác [GW-INFRA-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0095 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Gửi JWT Admin khi thử nghiệm nút 'Authorize / Try it out' từ giao diện Swagger qua Gateway xuống các microservice khác [GW-INFRA-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Gửi JWT Admin khi thử nghiệm nút 'Authorize / Try it out' từ giao diện Swagger qua Gateway xuống các microservice khác. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Từ Swagger UI gửi request có `Authorization: Bearer <JWT Admin>` tới `/api/contests`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: POST `/api/contests`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Từ Swagger UI gửi request có `Authorization: Bearer <JWT Admin>` tới `/api/contests`; Request: `POST `/api/contests``. |
| 8 | **Kết quả mong đợi** | Request từ Swagger UI đi qua `GatewayTokenPropagationMiddleware` và định tuyến sang `contest-cluster` thành công! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. GW-INFRA-0096 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0096 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/index.html` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/index.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:3000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. GW-INFRA-0097 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0097 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/v1/swagger.json` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/v1/swagger.json` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:3000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. GW-INFRA-0098 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0098 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/favicon-32x32.png` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:3000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. GW-INFRA-0099 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0099 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/oauth2-redirect.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:3000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. GW-INFRA-0100 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0100 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br` [GW-INFRA-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:3000` + `Accept-Encoding: gzip, br`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/health` với `Origin: http://localhost:3000; Accept-Encoding: gzip, br``. |
| 8 | **Kết quả mong đợi** | Gateway tự trả 200 Healthy tại chỗ và đính kèm CORS `http://localhost:3000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. GW-INFRA-0101 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0101 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html` với `Origin: http://localhost:5173; Accept-Encoding: identity`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/index.html` với `Origin: http://localhost:5173; Accept-Encoding: identity``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/index.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:5173` không nén. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. GW-INFRA-0102 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0102 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:5173` + `Accept-Encoding: identity`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json` với `Origin: http://localhost:5173; Accept-Encoding: identity`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/v1/swagger.json` với `Origin: http://localhost:5173; Accept-Encoding: identity``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/v1/swagger.json` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:5173` không nén. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. GW-INFRA-0103 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0103 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:5173` + `Accept-Encoding: identity`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:5173; Accept-Encoding: identity`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:5173; Accept-Encoding: identity``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/favicon-32x32.png` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:5173` không nén. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. GW-INFRA-0104 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0104 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:5173` + `Accept-Encoding: identity`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:5173; Accept-Encoding: identity`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:5173; Accept-Encoding: identity``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/oauth2-redirect.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:5173` không nén. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. GW-INFRA-0105 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0105 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:5173` + `Accept-Encoding: identity` [GW-INFRA-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:5173` + `Accept-Encoding: identity`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` với `Origin: http://localhost:5173; Accept-Encoding: identity`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/health` với `Origin: http://localhost:5173; Accept-Encoding: identity``. |
| 8 | **Kết quả mong đợi** | Gateway tự trả 200 Healthy tại chỗ và đính kèm CORS `http://localhost:5173` không nén. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. GW-INFRA-0106 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0106 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html` với `Origin: http://localhost:13000; Cache-Control: no-cache`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/index.html` với `Origin: http://localhost:13000; Cache-Control: no-cache``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/index.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:13000` làm mới dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. GW-INFRA-0107 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0107 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin `http://localhost:13000` + `Cache-Control: no-cache`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json` với `Origin: http://localhost:13000; Cache-Control: no-cache`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/v1/swagger.json` với `Origin: http://localhost:13000; Cache-Control: no-cache``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/v1/swagger.json` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:13000` làm mới dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. GW-INFRA-0108 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0108 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin `http://localhost:13000` + `Cache-Control: no-cache`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:13000; Cache-Control: no-cache`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/favicon-32x32.png` với `Origin: http://localhost:13000; Cache-Control: no-cache``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/favicon-32x32.png` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:13000` làm mới dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. GW-INFRA-0109 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0109 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin `http://localhost:13000` + `Cache-Control: no-cache`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:13000; Cache-Control: no-cache`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/oauth2-redirect.html` với `Origin: http://localhost:13000; Cache-Control: no-cache``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/oauth2-redirect.html` sang backend-cluster trả 200 và đính kèm CORS `http://localhost:13000` làm mới dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. GW-INFRA-0110 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0110 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:13000` + `Cache-Control: no-cache` [GW-INFRA-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/health` — Origin `http://localhost:13000` + `Cache-Control: no-cache`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` với `Origin: http://localhost:13000; Cache-Control: no-cache`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/health` với `Origin: http://localhost:13000; Cache-Control: no-cache``. |
| 8 | **Kết quả mong đợi** | Gateway tự trả 200 Healthy tại chỗ và đính kèm CORS `http://localhost:13000` làm mới dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. GW-INFRA-0111 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0111 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/index.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html` với `No Origin; X-Correlation-Id: probe-qa`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/index.html` với `No Origin; X-Correlation-Id: probe-qa``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/index.html` sang backend-cluster trả 200 và không gắn header `Access-Control-Allow-Origin` cho request không có Origin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. GW-INFRA-0112 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0112 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json` với `No Origin; X-Correlation-Id: probe-qa`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/v1/swagger.json` với `No Origin; X-Correlation-Id: probe-qa``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/v1/swagger.json` sang backend-cluster trả 200 và không gắn header `Access-Control-Allow-Origin` cho request không có Origin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. GW-INFRA-0113 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0113 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/favicon-32x32.png` với `No Origin; X-Correlation-Id: probe-qa`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/favicon-32x32.png` với `No Origin; X-Correlation-Id: probe-qa``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/favicon-32x32.png` sang backend-cluster trả 200 và không gắn header `Access-Control-Allow-Origin` cho request không có Origin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. GW-INFRA-0114 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0114 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/oauth2-redirect.html` với `No Origin; X-Correlation-Id: probe-qa`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/oauth2-redirect.html` với `No Origin; X-Correlation-Id: probe-qa``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/oauth2-redirect.html` sang backend-cluster trả 200 và không gắn header `Access-Control-Allow-Origin` cho request không có Origin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. GW-INFRA-0115 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0115 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng [GW-INFRA-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/health` — Probe nội bộ không gửi `Origin` + `X-Correlation-Id` riêng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` với `No Origin; X-Correlation-Id: probe-qa`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/health` với `No Origin; X-Correlation-Id: probe-qa``. |
| 8 | **Kết quả mong đợi** | Gateway tự trả 200 Healthy tại chỗ và không gắn header `Access-Control-Allow-Origin` cho request không có Origin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. GW-INFRA-0116 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0116 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/index.html` — Origin không tin cậy `https://untrusted-docs.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/index.html` với `Origin: https://untrusted-docs.test`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/index.html` với `Origin: https://untrusted-docs.test``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/index.html` sang backend-cluster trả 200 và từ chối cấp header CORS cho domain lạ `https://untrusted-docs.test`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. GW-INFRA-0117 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0117 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/v1/swagger.json` — Origin không tin cậy `https://untrusted-docs.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/v1/swagger.json` với `Origin: https://untrusted-docs.test`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/v1/swagger.json` với `Origin: https://untrusted-docs.test``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/v1/swagger.json` sang backend-cluster trả 200 và từ chối cấp header CORS cho domain lạ `https://untrusted-docs.test`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. GW-INFRA-0118 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0118 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/favicon-32x32.png` — Origin không tin cậy `https://untrusted-docs.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/favicon-32x32.png` với `Origin: https://untrusted-docs.test`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/favicon-32x32.png` với `Origin: https://untrusted-docs.test``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/favicon-32x32.png` sang backend-cluster trả 200 và từ chối cấp header CORS cho domain lạ `https://untrusted-docs.test`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. GW-INFRA-0119 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0119 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/swagger/oauth2-redirect.html` — Origin không tin cậy `https://untrusted-docs.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /swagger/index.html` qua Gateway kèm dữ liệu/header: GET `/swagger/oauth2-redirect.html` với `Origin: https://untrusted-docs.test`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/swagger/oauth2-redirect.html` với `Origin: https://untrusted-docs.test``. |
| 8 | **Kết quả mong đợi** | Chuyển tiếp chuẩn xác `/swagger/oauth2-redirect.html` sang backend-cluster trả 200 và từ chối cấp header CORS cho domain lạ `https://untrusted-docs.test`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. GW-INFRA-0120 — Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0120 |
| 3 | **Tên kiểm thử** | Swagger Proxy & Gateway Health — Kiểm chứng Swagger & Health trên `/health` — Origin không tin cậy `https://untrusted-docs.test` [GW-INFRA-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra định tuyến tài liệu OpenAPI `/swagger/*` và đầu dò sức khỏe `/health` của Gateway: Kiểm chứng Swagger & Health trên `/health` — Origin không tin cậy `https://untrusted-docs.test`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gateway & `backend-cluster` hoạt động ổn định. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: GET `/health` với `Origin: https://untrusted-docs.test`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra HTTP status, headers và số lệnh gọi upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Gateway & `backend-cluster` hoạt động ổn định; Request: `GET `/health` với `Origin: https://untrusted-docs.test``. |
| 8 | **Kết quả mong đợi** | Gateway tự trả 200 Healthy tại chỗ và từ chối cấp header CORS cho domain lạ `https://untrusted-docs.test`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs (AddHealthChecks/MapHealthChecks); gateway/appsettings.json (swagger-route); docker-compose.yml (healthcheck). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. GW-INFRA-0121 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0121 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. GW-INFRA-0122 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0122 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0122] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. GW-INFRA-0123 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0123 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0123] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. GW-INFRA-0124 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0124 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. GW-INFRA-0125 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0125 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. GW-INFRA-0126 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0126 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0126] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. GW-INFRA-0127 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0127 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0127] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. GW-INFRA-0128 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0128 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `backend-cluster` (/api/auth/me) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `backend-cluster` (/api/auth/me) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `backend-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Cluster `backend-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `backend-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. GW-INFRA-0129 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0129 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. GW-INFRA-0130 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0130 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0130] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. GW-INFRA-0131 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0131 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0131] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. GW-INFRA-0132 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0132 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. GW-INFRA-0133 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0133 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. GW-INFRA-0134 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0134 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0134] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. GW-INFRA-0135 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0135 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0135] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. GW-INFRA-0136 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0136 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `billing-cluster` (/api/subscriptions) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0136] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `billing-cluster` (/api/subscriptions) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `billing-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Cluster `billing-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `billing-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. GW-INFRA-0137 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0137 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0137] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. GW-INFRA-0138 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0138 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0138] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. GW-INFRA-0139 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0139 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0139] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. GW-INFRA-0140 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0140 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0140] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. GW-INFRA-0141 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0141 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0141] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. GW-INFRA-0142 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0142 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0142] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. GW-INFRA-0143 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0143 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0143] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. GW-INFRA-0144 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0144 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `payment-cluster` (/api/payments) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0144] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `payment-cluster` (/api/payments) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `payment-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Cluster `payment-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `payment-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. GW-INFRA-0145 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0145 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0145] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. GW-INFRA-0146 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0146 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0146] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. GW-INFRA-0147 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0147 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0147] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. GW-INFRA-0148 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0148 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0148] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. GW-INFRA-0149 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0149 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0149] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. GW-INFRA-0150 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0150 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0150] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. GW-INFRA-0151 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0151 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0151] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. GW-INFRA-0152 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0152 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `catalog-cluster` (/api/recipes) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0152] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `catalog-cluster` (/api/recipes) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `catalog-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Cluster `catalog-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `catalog-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. GW-INFRA-0153 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0153 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0153] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. GW-INFRA-0154 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0154 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0154] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. GW-INFRA-0155 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0155 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0155] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. GW-INFRA-0156 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0156 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0156] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. GW-INFRA-0157 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0157 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0157] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. GW-INFRA-0158 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0158 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0158] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. GW-INFRA-0159 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0159 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0159] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. GW-INFRA-0160 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0160 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `contest-cluster` (/api/contests) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0160] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `contest-cluster` (/api/contests) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `contest-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Cluster `contest-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `contest-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. GW-INFRA-0161 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0161 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0161] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. GW-INFRA-0162 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0162 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0162] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. GW-INFRA-0163 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0163 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0163] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. GW-INFRA-0164 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0164 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0164] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. GW-INFRA-0165 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0165 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0165] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. GW-INFRA-0166 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0166 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0166] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. GW-INFRA-0167 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0167 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0167] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. GW-INFRA-0168 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0168 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0168] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `community-cluster` (/api/feedbacks/paged) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `community-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Cluster `community-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `community-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. GW-INFRA-0169 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0169 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0169] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. GW-INFRA-0170 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0170 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0170] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. GW-INFRA-0171 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0171 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0171] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. GW-INFRA-0172 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0172 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0172] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. GW-INFRA-0173 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0173 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0173] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. GW-INFRA-0174 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0174 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0174] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. GW-INFRA-0175 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0175 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0175] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. GW-INFRA-0176 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0176 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0176] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `media-cluster` (/api/media/upload-ticket) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `media-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Cluster `media-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `media-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. GW-INFRA-0177 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0177 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường [GW-INFRA-0177] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Cô lập lỗi Bulkhead: khi cluster này sập hoàn toàn, 7 cluster còn lại vẫn phục vụ 200 OK bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Dừng duy nhất cluster mục tiêu; gửi request vào cluster sập (502) đồng thời gửi vào 7 cluster kia; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Cluster sập trả `502 Bad Gateway`; cả 7 cluster còn lại vẫn trả `200 OK` không bị hiệu ứng domino! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. GW-INFRA-0178 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0178 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace [GW-INFRA-0178] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Lỗi phân giải DNS nội bộ Docker (`Name or service not known`) -> trả `502 Bad Gateway` không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Trỏ địa chỉ cluster sang hostname không tồn tại `http://unreachable-host.invalid:5000`; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | YARP bắt `SocketException`/`HttpRequestException` và trả `502 Bad Gateway` sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. GW-INFRA-0179 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0179 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout` [GW-INFRA-0179] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream treo kết nối quá ngưỡng ActivityTimeout -> trả `504 Gateway Timeout`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Cấu hình timeout ngắn trong test và cho upstream ngủ vượt ngưỡng không gửi byte đầu; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | YARP hủy kết nối upstream và trả `504 Gateway Timeout` về client trong thời gian giới hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. GW-INFRA-0180 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0180 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway` [GW-INFRA-0180] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream đóng đột ngột socket TCP ngay sau khi nhận request nhưng trước khi trả HTTP status line -> `502 Bad Gateway`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Upstream chấp nhận TCP rồi `Abort()`/RST ngay lập tức; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Gateway trả `502 Bad Gateway` an toàn, không văng lỗi làm chết worker thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 181. GW-INFRA-0181 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0181 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502` [GW-INFRA-0181] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả mã lỗi `500 Internal Server Error` kèm JSON `ApiResponse` -> Gateway giữ nguyên `500` không đổi thành `502`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Upstream trả `500` với JSON `{"success":false,"message":"Unexpected error"}`; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `500` và body JSON của service để phân biệt lỗi logic ứng dụng (`500`) với lỗi mạng proxy (`502`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 182. GW-INFRA-0182 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0182 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503` [GW-INFRA-0182] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Upstream trả `503 Service Unavailable` (ví dụ `/health` hoặc Cloudinary thiếu cấu hình) -> Gateway giữ nguyên `503`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Upstream trả `503 Service Unavailable`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Upstream trả `503 Service Unavailable`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Upstream trả `503 Service Unavailable`; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác `503 Service Unavailable`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 183. GW-INFRA-0183 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0183 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream [GW-INFRA-0183] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Client hủy request giữa chừng (`AbortController.abort()`) -> Gateway hủy ngay `CancellationToken` xuống upstream. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Upstream đang xử lý chậm; client ngắt kết nối TCP; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | YARP truyền tín hiệu hủy (`RequestAborted`) xuống kết nối HTTP upstream giúp microservice dừng truy vấn SQL nặng sớm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 184. GW-INFRA-0184 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0184 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại [GW-INFRA-0184] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chịu lỗi `notification-cluster` (/api/notifications/push-config) — Tự động hồi phục tức thì (Zero-Restart Recovery) ngay khi cluster mục tiêu khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cluster `notification-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Cluster `notification-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Cluster `notification-cluster`: Cluster dừng (502) -> bật lại listener cluster (200) mà không restart Gateway; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Request kế tiếp tới Gateway lập tức nhận `200 OK`, không bị kẹt trạng thái lỗi cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 185. GW-INFRA-0185 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile bảo mật OWASP: chạy tiến trình Gateway bằng tài khoản non-root `USER app` [GW-INFRA-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0185 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile bảo mật OWASP: chạy tiến trình Gateway bằng tài khoản non-root `USER app` [GW-INFRA-0185] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Dockerfile bảo mật OWASP: chạy tiến trình Gateway bằng tài khoản non-root `USER app`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Kiểm tra `gateway/Dockerfile` và user hiệu lực trong container runtime. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `gateway/Dockerfile` và user hiệu lực trong container runtime. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Kiểm tra `gateway/Dockerfile` và user hiệu lực trong container runtime; Thao tác: `GET /health`. |
| 8 | **Kết quả mong đợi** | Container chạy dưới user không đặc quyền `app` (UID != 0), giảm thiểu rủi ro container breakout. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 186. GW-INFRA-0186 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile chỉ mở đúng cổng `8000` (`ASPNETCORE_URLS=http://+:8000`, `EXPOSE 8000`) [GW-INFRA-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0186 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile chỉ mở đúng cổng `8000` (`ASPNETCORE_URLS=http://+:8000`, `EXPOSE 8000`) [GW-INFRA-0186] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Dockerfile chỉ mở đúng cổng `8000` (`ASPNETCORE_URLS=http://+:8000`, `EXPOSE 8000`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Kiểm tra cấu hình mạng container `jamesthew-gateway`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra cấu hình mạng container `jamesthew-gateway`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Kiểm tra cấu hình mạng container `jamesthew-gateway`; Thao tác: `GET /health`. |
| 8 | **Kết quả mong đợi** | Gateway lắng nghe đúng cổng `8000`, trong khi 8 microservice chỉ `expose` nội bộ trên `jamesthew-internal-net` không mở cổng ra host! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 187. GW-INFRA-0187 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose cô lập mạng: 8 microservice không khai báo `ports:` ra host, mọi lưu lượng ngoài bắt buộc đi qua Gateway:8000 [GW-INFRA-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0187 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose cô lập mạng: 8 microservice không khai báo `ports:` ra host, mọi lưu lượng ngoài bắt buộc đi qua Gateway:8000 [GW-INFRA-0187] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Docker Compose cô lập mạng: 8 microservice không khai báo `ports:` ra host, mọi lưu lượng ngoài bắt buộc đi qua Gateway:8000. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đối chiếu `docker-compose.yml` cho toàn bộ 8 service phía sau Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `Kiểm tra kiến trúc mạng` qua Gateway kèm dữ liệu/header: Đối chiếu `docker-compose.yml` cho toàn bộ 8 service phía sau Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Đối chiếu `docker-compose.yml` cho toàn bộ 8 service phía sau Gateway; Thao tác: `Kiểm tra kiến trúc mạng`. |
| 8 | **Kết quả mong đợi** | Chỉ `gateway` (`8000`) và `frontend` (`3000`) map port ra ngoài; không thể bypass `GatewayTokenPropagationMiddleware` từ mạng ngoài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 188. GW-INFRA-0188 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose `depends_on` chờ các microservice đạt `service_healthy` trước khi mở cổng Gateway [GW-INFRA-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0188 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose `depends_on` chờ các microservice đạt `service_healthy` trước khi mở cổng Gateway [GW-INFRA-0188] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Docker Compose `depends_on` chờ các microservice đạt `service_healthy` trước khi mở cổng Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Kiểm tra cấu hình `depends_on` của `gateway` trong `docker-compose.yml`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `Khởi động stack` qua Gateway kèm dữ liệu/header: Kiểm tra cấu hình `depends_on` của `gateway` trong `docker-compose.yml`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Kiểm tra cấu hình `depends_on` của `gateway` trong `docker-compose.yml`; Thao tác: `Khởi động stack`. |
| 8 | **Kết quả mong đợi** | Gateway chỉ nhận lưu lượng sau khi `notification`, `media`, `billing`, `payment`, `contest`, `community`, `catalog` đã healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 189. GW-INFRA-0189 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose bắt buộc khai báo biến bí mật `JWT_KEY` và `FRONTEND_ORIGIN` (`:?_required`) trước khi chạy [GW-INFRA-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0189 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Docker Compose bắt buộc khai báo biến bí mật `JWT_KEY` và `FRONTEND_ORIGIN` (`:?_required`) trước khi chạy [GW-INFRA-0189] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Docker Compose bắt buộc khai báo biến bí mật `JWT_KEY` và `FRONTEND_ORIGIN` (`:?_required`) trước khi chạy. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Thử `docker compose config` khi thiếu `JWT_KEY` hoặc `FRONTEND_ORIGIN`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `Kiểm tra khởi chạy Compose` qua Gateway kèm dữ liệu/header: Thử `docker compose config` khi thiếu `JWT_KEY` hoặc `FRONTEND_ORIGIN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Thử `docker compose config` khi thiếu `JWT_KEY` hoặc `FRONTEND_ORIGIN`; Thao tác: `Kiểm tra khởi chạy Compose`. |
| 8 | **Kết quả mong đợi** | Compose báo lỗi thiếu biến bắt buộc ngay lập tức, không chạy với khóa rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 190. GW-INFRA-0190 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile multi-stage build dùng `/p:UseAppHost=false` trên `aspnet:10.0-alpine` không chứa mã nguồn `.cs` hay SDK trong image cuối [GW-INFRA-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0190 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Dockerfile multi-stage build dùng `/p:UseAppHost=false` trên `aspnet:10.0-alpine` không chứa mã nguồn `.cs` hay SDK trong image cuối [GW-INFRA-0190] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Dockerfile multi-stage build dùng `/p:UseAppHost=false` trên `aspnet:10.0-alpine` không chứa mã nguồn `.cs` hay SDK trong image cuối. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Kiểm tra nội dung `/app` ở stage `runtime`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `Inspect container image` qua Gateway kèm dữ liệu/header: Kiểm tra nội dung `/app` ở stage `runtime`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Kiểm tra nội dung `/app` ở stage `runtime`; Thao tác: `Inspect container image`. |
| 8 | **Kết quả mong đợi** | Stage runtime chỉ chứa DLL đã publish của `JamesThew.Gateway` và `JamesThew.Shared.Contracts`, giảm bề mặt tấn công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 191. GW-INFRA-0191 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải phản hồi danh mục lớn 5 MB JSON từ `catalog-cluster` qua Gateway không tràn bộ nhớ đệm [GW-INFRA-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0191 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải phản hồi danh mục lớn 5 MB JSON từ `catalog-cluster` qua Gateway không tràn bộ nhớ đệm [GW-INFRA-0191] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Truyền tải phản hồi danh mục lớn 5 MB JSON từ `catalog-cluster` qua Gateway không tràn bộ nhớ đệm. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả danh sách JSON 5 MB. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Upstream trả danh sách JSON 5 MB. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Upstream trả danh sách JSON 5 MB; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | YARP stream trực tiếp về client với mức cấp phát RAM phẳng, JSON toàn vẹn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 192. GW-INFRA-0192 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải request tạo vé upload media `/api/media/upload-ticket` và hoàn tất `/complete` không giữ file nhị phân 100 MiB tại Gateway [GW-INFRA-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0192 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Truyền tải request tạo vé upload media `/api/media/upload-ticket` và hoàn tất `/complete` không giữ file nhị phân 100 MiB tại Gateway [GW-INFRA-0192] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Truyền tải request tạo vé upload media `/api/media/upload-ticket` và hoàn tất `/complete` không giữ file nhị phân 100 MiB tại Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Kiểm tra luồng kiến trúc upload trực tiếp Cloudinary qua signed ticket. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Kiểm tra luồng kiến trúc upload trực tiếp Cloudinary qua signed ticket. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Kiểm tra luồng kiến trúc upload trực tiếp Cloudinary qua signed ticket; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Chỉ metadata JSON nhỏ đi qua Gateway (`media-cluster`), tránh nghẽn băng thông ingress khi người dùng tải video 100 MiB! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 193. GW-INFRA-0193 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Gửi request JSON body lớn 10 MB vào `POST /api/recipes` được stream xuyên suốt không lỗi cắt dòng [GW-INFRA-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0193 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Gửi request JSON body lớn 10 MB vào `POST /api/recipes` được stream xuyên suốt không lỗi cắt dòng [GW-INFRA-0193] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Gửi request JSON body lớn 10 MB vào `POST /api/recipes` được stream xuyên suốt không lỗi cắt dòng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi body JSON hợp lệ 10 MB. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/recipes` qua Gateway kèm dữ liệu/header: Client gửi body JSON hợp lệ 10 MB. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Client gửi body JSON hợp lệ 10 MB; Thao tác: `POST /api/recipes`. |
| 8 | **Kết quả mong đợi** | Upstream nhận đủ 10 MB dữ liệu chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 194. GW-INFRA-0194 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Tải đồng thời hỗn hợp 100 requests phân bổ đều qua cả 8 clusters trong cùng thời điểm [GW-INFRA-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0194 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Tải đồng thời hỗn hợp 100 requests phân bổ đều qua cả 8 clusters trong cùng thời điểm [GW-INFRA-0194] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Tải đồng thời hỗn hợp 100 requests phân bổ đều qua cả 8 clusters trong cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Bắn song song 100 requests vào 8 đường dẫn của 8 clusters. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `Mixed GET/POST` qua Gateway kèm dữ liệu/header: Bắn song song 100 requests vào 8 đường dẫn của 8 clusters. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Bắn song song 100 requests vào 8 đường dẫn của 8 clusters; Thao tác: `Mixed GET/POST`. |
| 8 | **Kết quả mong đợi** | 100% request định tuyến đúng về cluster tương ứng, không có bất kỳ request nào bị tráo đổi response giữa hai kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 195. GW-INFRA-0195 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Tái sử dụng kết nối TCP (`SocketsHttpHandler` connection pooling của YARP) tới các microservice nội bộ tránh cạn kiệt ephemeral ports [GW-INFRA-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0195 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Tái sử dụng kết nối TCP (`SocketsHttpHandler` connection pooling của YARP) tới các microservice nội bộ tránh cạn kiệt ephemeral ports [GW-INFRA-0195] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Tái sử dụng kết nối TCP (`SocketsHttpHandler` connection pooling của YARP) tới các microservice nội bộ tránh cạn kiệt ephemeral ports. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi liên tiếp 200 request `GET /api/categories` tới `catalog-cluster`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Gửi liên tiếp 200 request `GET /api/categories` tới `catalog-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Gửi liên tiếp 200 request `GET /api/categories` tới `catalog-cluster`; Thao tác: `GET /api/categories`. |
| 8 | **Kết quả mong đợi** | YARP tái sử dụng kết nối HTTP keep-alive trong pool thay vì mở 200 socket TCP mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 196. GW-INFRA-0196 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn URL quá dài (>8 KB) với mã `414 URI Too Long` hoặc `400` từ Kestrel mà không làm treo Gateway [GW-INFRA-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0196 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn URL quá dài (>8 KB) với mã `414 URI Too Long` hoặc `400` từ Kestrel mà không làm treo Gateway [GW-INFRA-0196] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Xử lý an toàn URL quá dài (>8 KB) với mã `414 URI Too Long` hoặc `400` từ Kestrel mà không làm treo Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi URL có path/query dài 32 KB. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes?...` qua Gateway kèm dữ liệu/header: Gửi URL có path/query dài 32 KB. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Gửi URL có path/query dài 32 KB; Thao tác: `GET /api/recipes?...`. |
| 8 | **Kết quả mong đợi** | Kestrel từ chối sạch ở tầng giao thức, tiến trình Gateway vẫn khỏe mạnh (`GET /health` -> 200). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 197. GW-INFRA-0197 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn HTTP method lạ/tùy chỉnh `TRACE` hoặc `CONNECT` không cho phép proxy tunneling trái phép [GW-INFRA-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0197 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Xử lý an toàn HTTP method lạ/tùy chỉnh `TRACE` hoặc `CONNECT` không cho phép proxy tunneling trái phép [GW-INFRA-0197] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Xử lý an toàn HTTP method lạ/tùy chỉnh `TRACE` hoặc `CONNECT` không cho phép proxy tunneling trái phép. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi `CONNECT internal-sqlserver:1433 HTTP/1.1` tới Gateway. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Gửi `CONNECT internal-sqlserver:1433 HTTP/1.1` tới Gateway. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Gửi `CONNECT internal-sqlserver:1433 HTTP/1.1` tới Gateway; Thao tác: `CONNECT`. |
| 8 | **Kết quả mong đợi** | Gateway không phải forward HTTP proxy mở; từ chối hoàn toàn kết nối `CONNECT` tới tài nguyên nội bộ như SQL/Redis/RabbitMQ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 198. GW-INFRA-0198 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Chặn truy cập gián tiếp vào SQL Server (1433), Redis (6379), RabbitMQ (5672) qua thao túng header `Host` tại Gateway [GW-INFRA-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0198 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Chặn truy cập gián tiếp vào SQL Server (1433), Redis (6379), RabbitMQ (5672) qua thao túng header `Host` tại Gateway [GW-INFRA-0198] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Chặn truy cập gián tiếp vào SQL Server (1433), Redis (6379), RabbitMQ (5672) qua thao túng header `Host` tại Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi `GET /api/recipes` với `Host: sqlserver:1433` hoặc `Host: redis:6379`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Gửi `GET /api/recipes` với `Host: sqlserver:1433` hoặc `Host: redis:6379`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Gửi `GET /api/recipes` với `Host: sqlserver:1433` hoặc `Host: redis:6379`; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | YARP chỉ định tuyến tới địa chỉ cố định khai báo trong `Clusters.*.Destinations` (`catalog-service:5003`), chống hoàn toàn SSRF qua `Host` header! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 199. GW-INFRA-0199 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn header `Content-Disposition` khi tương lai xuất báo cáo/tệp tải về qua Gateway [GW-INFRA-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0199 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn header `Content-Disposition` khi tương lai xuất báo cáo/tệp tải về qua Gateway [GW-INFRA-0199] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Bảo toàn header `Content-Disposition` khi tương lai xuất báo cáo/tệp tải về qua Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả `Content-Disposition: attachment; filename="report.csv"`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/users/revenue` qua Gateway kèm dữ liệu/header: Upstream trả `Content-Disposition: attachment; filename="report.csv"`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Upstream trả `Content-Disposition: attachment; filename="report.csv"`; Thao tác: `GET /api/users/revenue`. |
| 8 | **Kết quả mong đợi** | Client nhận nguyên vẹn header tải tệp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 200. GW-INFRA-0200 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn nhiều header `Set-Cookie` đồng thời trong một phản hồi (ví dụ refresh cookie + guest vote cookie) [GW-INFRA-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0200 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Bảo toàn nhiều header `Set-Cookie` đồng thời trong một phản hồi (ví dụ refresh cookie + guest vote cookie) [GW-INFRA-0200] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Bảo toàn nhiều header `Set-Cookie` đồng thời trong một phản hồi (ví dụ refresh cookie + guest vote cookie). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả 2 dòng `Set-Cookie` riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/contests/entries/4001/vote` qua Gateway kèm dữ liệu/header: Upstream trả 2 dòng `Set-Cookie` riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Upstream trả 2 dòng `Set-Cookie` riêng biệt; Thao tác: `POST /api/contests/entries/4001/vote`. |
| 8 | **Kết quả mong đợi** | Cả 2 dòng `Set-Cookie` đều đến trình duyệt nguyên vẹn, không bị ghi đè mất 1 cookie. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 201. GW-INFRA-0201 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #1 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0201 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #1 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0201] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #1 trên `backend-cluster` (`GET /api/auth/me`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 11 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Chuỗi 11 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 11 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Tất cả `11` requests tới `backend-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 202. GW-INFRA-0202 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #2 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0202 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #2 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0202] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #2 trên `billing-cluster` (`GET /api/subscriptions`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 12 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Chuỗi 12 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 12 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Tất cả `12` requests tới `billing-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 203. GW-INFRA-0203 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #3 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0203 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #3 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0203] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #3 trên `payment-cluster` (`GET /api/payments`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 13 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Chuỗi 13 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 13 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Tất cả `13` requests tới `payment-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 204. GW-INFRA-0204 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #4 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0204 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #4 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0204] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #4 trên `catalog-cluster` (`GET /api/recipes`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 14 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Chuỗi 14 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 14 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Tất cả `14` requests tới `catalog-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 205. GW-INFRA-0205 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #5 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0205 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #5 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0205] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #5 trên `contest-cluster` (`GET /api/contests`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 15 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Chuỗi 15 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 15 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Tất cả `15` requests tới `contest-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 206. GW-INFRA-0206 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #6 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0206 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #6 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0206] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #6 trên `community-cluster` (`GET /api/feedbacks/paged`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 16 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Chuỗi 16 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 16 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Tất cả `16` requests tới `community-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 207. GW-INFRA-0207 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #7 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0207 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #7 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0207] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #7 trên `media-cluster` (`POST /api/media/upload-ticket`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 17 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Chuỗi 17 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 17 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Tất cả `17` requests tới `media-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 208. GW-INFRA-0208 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #8 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0208 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #8 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0208] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #8 trên `notification-cluster` (`GET /api/notifications/push-config`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 18 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Chuỗi 18 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 18 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Tất cả `18` requests tới `notification-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 209. GW-INFRA-0209 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #9 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0209 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #9 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0209] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #9 trên `backend-cluster` (`GET /api/auth/me`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 19 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Chuỗi 19 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 19 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Tất cả `19` requests tới `backend-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 210. GW-INFRA-0210 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #10 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0210 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #10 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0210] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #10 trên `billing-cluster` (`GET /api/subscriptions`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 20 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Chuỗi 20 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 20 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Tất cả `20` requests tới `billing-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 211. GW-INFRA-0211 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #11 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0211 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #11 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0211] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #11 trên `payment-cluster` (`GET /api/payments`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 21 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Chuỗi 21 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 21 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Tất cả `21` requests tới `payment-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 212. GW-INFRA-0212 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #12 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0212 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #12 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0212] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #12 trên `catalog-cluster` (`GET /api/recipes`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 22 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Chuỗi 22 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 22 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Tất cả `22` requests tới `catalog-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 213. GW-INFRA-0213 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #13 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0213 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #13 trên `contest-cluster` (`GET /api/contests`) [GW-INFRA-0213] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #13 trên `contest-cluster` (`GET /api/contests`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 23 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Chuỗi 23 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 23 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/contests`. |
| 8 | **Kết quả mong đợi** | Tất cả `23` requests tới `contest-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 214. GW-INFRA-0214 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #14 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0214 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #14 trên `community-cluster` (`GET /api/feedbacks/paged`) [GW-INFRA-0214] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #14 trên `community-cluster` (`GET /api/feedbacks/paged`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 24 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Chuỗi 24 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 24 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/feedbacks/paged`. |
| 8 | **Kết quả mong đợi** | Tất cả `24` requests tới `community-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 215. GW-INFRA-0215 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #15 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0215 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #15 trên `media-cluster` (`POST /api/media/upload-ticket`) [GW-INFRA-0215] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #15 trên `media-cluster` (`POST /api/media/upload-ticket`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 25 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Chuỗi 25 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 25 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `POST /api/media/upload-ticket`. |
| 8 | **Kết quả mong đợi** | Tất cả `25` requests tới `media-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 216. GW-INFRA-0216 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #16 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0216 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #16 trên `notification-cluster` (`GET /api/notifications/push-config`) [GW-INFRA-0216] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #16 trên `notification-cluster` (`GET /api/notifications/push-config`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 26 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/notifications/push-config` qua Gateway kèm dữ liệu/header: Chuỗi 26 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 26 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/notifications/push-config`. |
| 8 | **Kết quả mong đợi** | Tất cả `26` requests tới `notification-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 217. GW-INFRA-0217 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #17 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0217 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #17 trên `backend-cluster` (`GET /api/auth/me`) [GW-INFRA-0217] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #17 trên `backend-cluster` (`GET /api/auth/me`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 27 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: Chuỗi 27 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 27 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/auth/me`. |
| 8 | **Kết quả mong đợi** | Tất cả `27` requests tới `backend-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 218. GW-INFRA-0218 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #18 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0218 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #18 trên `billing-cluster` (`GET /api/subscriptions`) [GW-INFRA-0218] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #18 trên `billing-cluster` (`GET /api/subscriptions`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 28 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Chuỗi 28 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 28 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/subscriptions`. |
| 8 | **Kết quả mong đợi** | Tất cả `28` requests tới `billing-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 219. GW-INFRA-0219 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #19 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0219 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #19 trên `payment-cluster` (`GET /api/payments`) [GW-INFRA-0219] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #19 trên `payment-cluster` (`GET /api/payments`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 29 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Chuỗi 29 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 29 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/payments`. |
| 8 | **Kết quả mong đợi** | Tất cả `29` requests tới `payment-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 220. GW-INFRA-0220 — Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #20 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | GW-INFRA-0220 |
| 3 | **Tên kiểm thử** | Chịu lỗi, Hiệu năng & Hạ tầng Container — Kiểm thử ổn định tải & bộ nhớ luồng proxy #20 trên `catalog-cluster` (`GET /api/recipes`) [GW-INFRA-0220] |
| 4 | **Mô tả kiểm thử** | Xác minh khả năng cô lập sự cố, xử lý timeout/hủy kết nối và bảo mật container của API Gateway: Kiểm thử ổn định tải & bộ nhớ luồng proxy #20 trên `catalog-cluster` (`GET /api/recipes`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Chuỗi 30 requests liên tiếp mang JWT và correlation ID riêng biệt. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Chuỗi 30 requests liên tiếp mang JWT và correlation ID riêng biệt. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã lỗi 502/504/200, tín hiệu hủy RequestAborted và cô lập giữa 8 clusters. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập hạ tầng: Chuỗi 30 requests liên tiếp mang JWT và correlation ID riêng biệt; Thao tác: `GET /api/recipes`. |
| 8 | **Kết quả mong đợi** | Tất cả `30` requests tới `catalog-cluster` đều hoàn tất 200 OK, giữ đúng `X-Correlation-Id` và `X-User-Id` từng lượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/Dockerfile; docker-compose.yml; YARP Forwarder Resilience. Thiết kế test case chi tiết; chưa chạy thực tế. |
