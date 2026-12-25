# GW-ROUTE — Chuyển tiếp định tuyến YARP tới 8 Upstream Clusters & Bảo toàn HTTP Contract

- **Service:** `09-gateway` — API Gateway (YARP Reverse Proxy .NET 10)
- **Phạm vi định tuyến / Middleware:** Toàn bộ **46 YARP Route Definitions** trong `gateway/appsettings.json` phân phối tới **8 Clusters**: `backend-cluster` (`:5000`), `billing-cluster` (`:5002`), `catalog-cluster` (`:5003`), `contest-cluster` (`:5004`), `payment-cluster` (`:5005`), `media-cluster` (`:5006`), `notification-cluster` (`:5007`), `community-cluster` (`:5008`)
- **Mã nguồn đối chiếu:** `gateway/appsettings.json`, `gateway/appsettings.Development.json`, `gateway/Program.cs`, `docker-compose.yml`
- **Fixture chuẩn:** 8 WireMock / TestServer upstream stubs ghi lại toàn bộ verb, path, query, headers (`Authorization`, `Cookie`, `Set-Cookie`, `Idempotency-Key`, `X-Forwarded-*`) và body; kiểm tra cả cấu hình Docker DNS (`Production`) lẫn `localhost` (`Development`) và biến môi trường override.
- **Tổng số test case:** **280** (`Critical`: 67 · `Major`: 171 · `Minor`: 42)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `GW-ROUTE-0001` | Route `api-route` (POST /api/auth/login) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0001] | Critical | Untested |
| 2 | `GW-ROUTE-0002` | Route `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0002] | Major | Untested |
| 3 | `GW-ROUTE-0003` | Route `api-route` (POST /api/auth/login) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0003] | Major | Untested |
| 4 | `GW-ROUTE-0004` | Route `api-route` (POST /api/auth/login) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0004] | Minor | Untested |
| 5 | `GW-ROUTE-0005` | Route `swagger-route` (GET /swagger/v1/swagger.json) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0005] | Major | Untested |
| 6 | `GW-ROUTE-0006` | Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0006] | Major | Untested |
| 7 | `GW-ROUTE-0007` | Route `swagger-route` (GET /swagger/v1/swagger.json) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0007] | Major | Untested |
| 8 | `GW-ROUTE-0008` | Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0008] | Minor | Untested |
| 9 | `GW-ROUTE-0009` | Route `signalr-route` (POST /hub/legacy/negotiate) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0009] | Major | Untested |
| 10 | `GW-ROUTE-0010` | Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0010] | Major | Untested |
| 11 | `GW-ROUTE-0011` | Route `signalr-route` (POST /hub/legacy/negotiate) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0011] | Major | Untested |
| 12 | `GW-ROUTE-0012` | Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0012] | Minor | Untested |
| 13 | `GW-ROUTE-0013` | Route `notifications-route` (GET /api/notifications/summary) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0013] | Critical | Untested |
| 14 | `GW-ROUTE-0014` | Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0014] | Major | Untested |
| 15 | `GW-ROUTE-0015` | Route `notifications-route` (GET /api/notifications/summary) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0015] | Major | Untested |
| 16 | `GW-ROUTE-0016` | Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0016] | Major | Untested |
| 17 | `GW-ROUTE-0017` | Route `notifications-root-route` (GET /api/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0017] | Critical | Untested |
| 18 | `GW-ROUTE-0018` | Route `notifications-root-route` (GET /api/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0018] | Major | Untested |
| 19 | `GW-ROUTE-0019` | Route `notifications-root-route` (GET /api/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0019] | Major | Untested |
| 20 | `GW-ROUTE-0020` | Route `notifications-root-route` (GET /api/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0020] | Major | Untested |
| 21 | `GW-ROUTE-0021` | Route `media-route` (POST /api/media/upload-ticket) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0021] | Critical | Untested |
| 22 | `GW-ROUTE-0022` | Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0022] | Major | Untested |
| 23 | `GW-ROUTE-0023` | Route `media-route` (POST /api/media/upload-ticket) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0023] | Major | Untested |
| 24 | `GW-ROUTE-0024` | Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0024] | Minor | Untested |
| 25 | `GW-ROUTE-0025` | Route `media-root-route` (GET /api/media) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0025] | Critical | Untested |
| 26 | `GW-ROUTE-0026` | Route `media-root-route` (GET /api/media) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0026] | Major | Untested |
| 27 | `GW-ROUTE-0027` | Route `media-root-route` (GET /api/media) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0027] | Major | Untested |
| 28 | `GW-ROUTE-0028` | Route `media-root-route` (GET /api/media) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0028] | Minor | Untested |
| 29 | `GW-ROUTE-0029` | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0029] | Critical | Untested |
| 30 | `GW-ROUTE-0030` | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0030] | Major | Untested |
| 31 | `GW-ROUTE-0031` | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0031] | Major | Untested |
| 32 | `GW-ROUTE-0032` | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0032] | Major | Untested |
| 33 | `GW-ROUTE-0033` | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0033] | Critical | Untested |
| 34 | `GW-ROUTE-0034` | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0034] | Major | Untested |
| 35 | `GW-ROUTE-0035` | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0035] | Major | Untested |
| 36 | `GW-ROUTE-0036` | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0036] | Major | Untested |
| 37 | `GW-ROUTE-0037` | Route `billing-payments-route` (POST /api/payments/charge) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0037] | Critical | Untested |
| 38 | `GW-ROUTE-0038` | Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0038] | Major | Untested |
| 39 | `GW-ROUTE-0039` | Route `billing-payments-route` (POST /api/payments/charge) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0039] | Major | Untested |
| 40 | `GW-ROUTE-0040` | Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0040] | Major | Untested |
| 41 | `GW-ROUTE-0041` | Route `billing-payments-root-route` (GET /api/payments) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0041] | Critical | Untested |
| 42 | `GW-ROUTE-0042` | Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0042] | Major | Untested |
| 43 | `GW-ROUTE-0043` | Route `billing-payments-root-route` (GET /api/payments) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0043] | Major | Untested |
| 44 | `GW-ROUTE-0044` | Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0044] | Major | Untested |
| 45 | `GW-ROUTE-0045` | Route `contests-route` (GET /api/contests/3001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0045] | Critical | Untested |
| 46 | `GW-ROUTE-0046` | Route `contests-route` (GET /api/contests/3001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0046] | Major | Untested |
| 47 | `GW-ROUTE-0047` | Route `contests-route` (GET /api/contests/3001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0047] | Major | Untested |
| 48 | `GW-ROUTE-0048` | Route `contests-route` (GET /api/contests/3001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0048] | Minor | Untested |
| 49 | `GW-ROUTE-0049` | Route `contests-root-route` (GET /api/contests) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0049] | Critical | Untested |
| 50 | `GW-ROUTE-0050` | Route `contests-root-route` (GET /api/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0050] | Major | Untested |
| 51 | `GW-ROUTE-0051` | Route `contests-root-route` (GET /api/contests) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0051] | Major | Untested |
| 52 | `GW-ROUTE-0052` | Route `contests-root-route` (GET /api/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0052] | Minor | Untested |
| 53 | `GW-ROUTE-0053` | Route `announcements-route` (DELETE /api/announcements/5001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0053] | Critical | Untested |
| 54 | `GW-ROUTE-0054` | Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0054] | Major | Untested |
| 55 | `GW-ROUTE-0055` | Route `announcements-route` (DELETE /api/announcements/5001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0055] | Major | Untested |
| 56 | `GW-ROUTE-0056` | Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0056] | Minor | Untested |
| 57 | `GW-ROUTE-0057` | Route `announcements-root-route` (GET /api/announcements) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0057] | Critical | Untested |
| 58 | `GW-ROUTE-0058` | Route `announcements-root-route` (GET /api/announcements) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0058] | Major | Untested |
| 59 | `GW-ROUTE-0059` | Route `announcements-root-route` (GET /api/announcements) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0059] | Major | Untested |
| 60 | `GW-ROUTE-0060` | Route `announcements-root-route` (GET /api/announcements) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0060] | Minor | Untested |
| 61 | `GW-ROUTE-0061` | Route `feedbacks-route` (GET /api/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0061] | Critical | Untested |
| 62 | `GW-ROUTE-0062` | Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0062] | Major | Untested |
| 63 | `GW-ROUTE-0063` | Route `feedbacks-route` (GET /api/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0063] | Major | Untested |
| 64 | `GW-ROUTE-0064` | Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0064] | Minor | Untested |
| 65 | `GW-ROUTE-0065` | Route `feedbacks-root-route` (POST /api/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0065] | Critical | Untested |
| 66 | `GW-ROUTE-0066` | Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0066] | Major | Untested |
| 67 | `GW-ROUTE-0067` | Route `feedbacks-root-route` (POST /api/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0067] | Major | Untested |
| 68 | `GW-ROUTE-0068` | Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0068] | Minor | Untested |
| 69 | `GW-ROUTE-0069` | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0069] | Critical | Untested |
| 70 | `GW-ROUTE-0070` | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0070] | Major | Untested |
| 71 | `GW-ROUTE-0071` | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0071] | Major | Untested |
| 72 | `GW-ROUTE-0072` | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0072] | Minor | Untested |
| 73 | `GW-ROUTE-0073` | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0073] | Critical | Untested |
| 74 | `GW-ROUTE-0074` | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0074] | Major | Untested |
| 75 | `GW-ROUTE-0075` | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0075] | Major | Untested |
| 76 | `GW-ROUTE-0076` | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0076] | Minor | Untested |
| 77 | `GW-ROUTE-0077` | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0077] | Critical | Untested |
| 78 | `GW-ROUTE-0078` | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0078] | Major | Untested |
| 79 | `GW-ROUTE-0079` | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0079] | Major | Untested |
| 80 | `GW-ROUTE-0080` | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0080] | Minor | Untested |
| 81 | `GW-ROUTE-0081` | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0081] | Critical | Untested |
| 82 | `GW-ROUTE-0082` | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0082] | Major | Untested |
| 83 | `GW-ROUTE-0083` | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0083] | Major | Untested |
| 84 | `GW-ROUTE-0084` | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0084] | Minor | Untested |
| 85 | `GW-ROUTE-0085` | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0085] | Critical | Untested |
| 86 | `GW-ROUTE-0086` | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0086] | Major | Untested |
| 87 | `GW-ROUTE-0087` | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0087] | Major | Untested |
| 88 | `GW-ROUTE-0088` | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0088] | Minor | Untested |
| 89 | `GW-ROUTE-0089` | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0089] | Critical | Untested |
| 90 | `GW-ROUTE-0090` | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0090] | Major | Untested |
| 91 | `GW-ROUTE-0091` | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0091] | Major | Untested |
| 92 | `GW-ROUTE-0092` | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0092] | Minor | Untested |
| 93 | `GW-ROUTE-0093` | Route `recipe-share-route` (POST /api/recipes/501/share) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0093] | Critical | Untested |
| 94 | `GW-ROUTE-0094` | Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0094] | Major | Untested |
| 95 | `GW-ROUTE-0095` | Route `recipe-share-route` (POST /api/recipes/501/share) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0095] | Major | Untested |
| 96 | `GW-ROUTE-0096` | Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0096] | Minor | Untested |
| 97 | `GW-ROUTE-0097` | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0097] | Critical | Untested |
| 98 | `GW-ROUTE-0098` | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0098] | Major | Untested |
| 99 | `GW-ROUTE-0099` | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0099] | Major | Untested |
| 100 | `GW-ROUTE-0100` | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0100] | Minor | Untested |
| 101 | `GW-ROUTE-0101` | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0101] | Critical | Untested |
| 102 | `GW-ROUTE-0102` | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0102] | Major | Untested |
| 103 | `GW-ROUTE-0103` | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0103] | Major | Untested |
| 104 | `GW-ROUTE-0104` | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0104] | Minor | Untested |
| 105 | `GW-ROUTE-0105` | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0105] | Critical | Untested |
| 106 | `GW-ROUTE-0106` | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0106] | Major | Untested |
| 107 | `GW-ROUTE-0107` | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0107] | Major | Untested |
| 108 | `GW-ROUTE-0108` | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0108] | Major | Untested |
| 109 | `GW-ROUTE-0109` | Route `notification-hub-root-route` (GET /hub/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0109] | Critical | Untested |
| 110 | `GW-ROUTE-0110` | Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0110] | Major | Untested |
| 111 | `GW-ROUTE-0111` | Route `notification-hub-root-route` (GET /hub/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0111] | Major | Untested |
| 112 | `GW-ROUTE-0112` | Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0112] | Major | Untested |
| 113 | `GW-ROUTE-0113` | Route `contest-hub-route` (POST /hub/contests/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0113] | Critical | Untested |
| 114 | `GW-ROUTE-0114` | Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0114] | Major | Untested |
| 115 | `GW-ROUTE-0115` | Route `contest-hub-route` (POST /hub/contests/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0115] | Major | Untested |
| 116 | `GW-ROUTE-0116` | Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0116] | Major | Untested |
| 117 | `GW-ROUTE-0117` | Route `contest-hub-root-route` (GET /hub/contests) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0117] | Critical | Untested |
| 118 | `GW-ROUTE-0118` | Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0118] | Major | Untested |
| 119 | `GW-ROUTE-0119` | Route `contest-hub-root-route` (GET /hub/contests) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0119] | Major | Untested |
| 120 | `GW-ROUTE-0120` | Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0120] | Major | Untested |
| 121 | `GW-ROUTE-0121` | Route `recipes-route` (GET /api/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0121] | Major | Untested |
| 122 | `GW-ROUTE-0122` | Route `recipes-route` (GET /api/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0122] | Major | Untested |
| 123 | `GW-ROUTE-0123` | Route `recipes-route` (GET /api/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0123] | Major | Untested |
| 124 | `GW-ROUTE-0124` | Route `recipes-route` (GET /api/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0124] | Minor | Untested |
| 125 | `GW-ROUTE-0125` | Route `recipes-root-route` (GET /api/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0125] | Critical | Untested |
| 126 | `GW-ROUTE-0126` | Route `recipes-root-route` (GET /api/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0126] | Major | Untested |
| 127 | `GW-ROUTE-0127` | Route `recipes-root-route` (GET /api/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0127] | Major | Untested |
| 128 | `GW-ROUTE-0128` | Route `recipes-root-route` (GET /api/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0128] | Minor | Untested |
| 129 | `GW-ROUTE-0129` | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0129] | Major | Untested |
| 130 | `GW-ROUTE-0130` | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0130] | Major | Untested |
| 131 | `GW-ROUTE-0131` | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0131] | Major | Untested |
| 132 | `GW-ROUTE-0132` | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0132] | Minor | Untested |
| 133 | `GW-ROUTE-0133` | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0133] | Critical | Untested |
| 134 | `GW-ROUTE-0134` | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0134] | Major | Untested |
| 135 | `GW-ROUTE-0135` | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0135] | Major | Untested |
| 136 | `GW-ROUTE-0136` | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0136] | Minor | Untested |
| 137 | `GW-ROUTE-0137` | Route `tips-route` (GET /api/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0137] | Major | Untested |
| 138 | `GW-ROUTE-0138` | Route `tips-route` (GET /api/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0138] | Major | Untested |
| 139 | `GW-ROUTE-0139` | Route `tips-route` (GET /api/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0139] | Major | Untested |
| 140 | `GW-ROUTE-0140` | Route `tips-route` (GET /api/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0140] | Minor | Untested |
| 141 | `GW-ROUTE-0141` | Route `tips-root-route` (GET /api/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0141] | Critical | Untested |
| 142 | `GW-ROUTE-0142` | Route `tips-root-route` (GET /api/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0142] | Major | Untested |
| 143 | `GW-ROUTE-0143` | Route `tips-root-route` (GET /api/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0143] | Major | Untested |
| 144 | `GW-ROUTE-0144` | Route `tips-root-route` (GET /api/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0144] | Minor | Untested |
| 145 | `GW-ROUTE-0145` | Route `versioned-tips-route` (GET /api/v1/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0145] | Major | Untested |
| 146 | `GW-ROUTE-0146` | Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0146] | Major | Untested |
| 147 | `GW-ROUTE-0147` | Route `versioned-tips-route` (GET /api/v1/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0147] | Major | Untested |
| 148 | `GW-ROUTE-0148` | Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0148] | Minor | Untested |
| 149 | `GW-ROUTE-0149` | Route `versioned-tips-root-route` (GET /api/v1/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0149] | Critical | Untested |
| 150 | `GW-ROUTE-0150` | Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0150] | Major | Untested |
| 151 | `GW-ROUTE-0151` | Route `versioned-tips-root-route` (GET /api/v1/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0151] | Major | Untested |
| 152 | `GW-ROUTE-0152` | Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0152] | Minor | Untested |
| 153 | `GW-ROUTE-0153` | Route `categories-route` (GET /api/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0153] | Major | Untested |
| 154 | `GW-ROUTE-0154` | Route `categories-route` (GET /api/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0154] | Major | Untested |
| 155 | `GW-ROUTE-0155` | Route `categories-route` (GET /api/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0155] | Major | Untested |
| 156 | `GW-ROUTE-0156` | Route `categories-route` (GET /api/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0156] | Minor | Untested |
| 157 | `GW-ROUTE-0157` | Route `categories-root-route` (GET /api/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0157] | Critical | Untested |
| 158 | `GW-ROUTE-0158` | Route `categories-root-route` (GET /api/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0158] | Major | Untested |
| 159 | `GW-ROUTE-0159` | Route `categories-root-route` (GET /api/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0159] | Major | Untested |
| 160 | `GW-ROUTE-0160` | Route `categories-root-route` (GET /api/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0160] | Minor | Untested |
| 161 | `GW-ROUTE-0161` | Route `versioned-categories-route` (GET /api/v1/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0161] | Major | Untested |
| 162 | `GW-ROUTE-0162` | Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0162] | Major | Untested |
| 163 | `GW-ROUTE-0163` | Route `versioned-categories-route` (GET /api/v1/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0163] | Major | Untested |
| 164 | `GW-ROUTE-0164` | Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0164] | Minor | Untested |
| 165 | `GW-ROUTE-0165` | Route `versioned-categories-root-route` (GET /api/v1/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0165] | Critical | Untested |
| 166 | `GW-ROUTE-0166` | Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0166] | Major | Untested |
| 167 | `GW-ROUTE-0167` | Route `versioned-categories-root-route` (GET /api/v1/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0167] | Major | Untested |
| 168 | `GW-ROUTE-0168` | Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0168] | Minor | Untested |
| 169 | `GW-ROUTE-0169` | Route `faqs-route` (GET /api/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0169] | Major | Untested |
| 170 | `GW-ROUTE-0170` | Route `faqs-route` (GET /api/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0170] | Major | Untested |
| 171 | `GW-ROUTE-0171` | Route `faqs-route` (GET /api/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0171] | Major | Untested |
| 172 | `GW-ROUTE-0172` | Route `faqs-route` (GET /api/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0172] | Minor | Untested |
| 173 | `GW-ROUTE-0173` | Route `faqs-root-route` (GET /api/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0173] | Critical | Untested |
| 174 | `GW-ROUTE-0174` | Route `faqs-root-route` (GET /api/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0174] | Major | Untested |
| 175 | `GW-ROUTE-0175` | Route `faqs-root-route` (GET /api/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0175] | Major | Untested |
| 176 | `GW-ROUTE-0176` | Route `faqs-root-route` (GET /api/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0176] | Minor | Untested |
| 177 | `GW-ROUTE-0177` | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0177] | Major | Untested |
| 178 | `GW-ROUTE-0178` | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0178] | Major | Untested |
| 179 | `GW-ROUTE-0179` | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0179] | Major | Untested |
| 180 | `GW-ROUTE-0180` | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0180] | Minor | Untested |
| 181 | `GW-ROUTE-0181` | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0181] | Critical | Untested |
| 182 | `GW-ROUTE-0182` | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0182] | Major | Untested |
| 183 | `GW-ROUTE-0183` | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0183] | Major | Untested |
| 184 | `GW-ROUTE-0184` | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0184] | Minor | Untested |
| 185 | `GW-ROUTE-0185` | Catch-all `api-route` (POST /api/auth/register) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0185] | Critical | Untested |
| 186 | `GW-ROUTE-0186` | Catch-all `api-route` (POST /api/auth/register) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0186] | Critical | Untested |
| 187 | `GW-ROUTE-0187` | Catch-all `api-route` (POST /api/auth/register) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0187] | Major | Untested |
| 188 | `GW-ROUTE-0188` | Catch-all `api-route` (POST /api/auth/register) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0188] | Major | Untested |
| 189 | `GW-ROUTE-0189` | Catch-all `api-route` (POST /api/auth/login) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0189] | Critical | Untested |
| 190 | `GW-ROUTE-0190` | Catch-all `api-route` (POST /api/auth/login) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0190] | Critical | Untested |
| 191 | `GW-ROUTE-0191` | Catch-all `api-route` (POST /api/auth/login) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0191] | Major | Untested |
| 192 | `GW-ROUTE-0192` | Catch-all `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0192] | Major | Untested |
| 193 | `GW-ROUTE-0193` | Catch-all `api-route` (POST /api/auth/refresh-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0193] | Critical | Untested |
| 194 | `GW-ROUTE-0194` | Catch-all `api-route` (POST /api/auth/refresh-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0194] | Critical | Untested |
| 195 | `GW-ROUTE-0195` | Catch-all `api-route` (POST /api/auth/refresh-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0195] | Major | Untested |
| 196 | `GW-ROUTE-0196` | Catch-all `api-route` (POST /api/auth/refresh-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0196] | Major | Untested |
| 197 | `GW-ROUTE-0197` | Catch-all `api-route` (POST /api/auth/revoke-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0197] | Critical | Untested |
| 198 | `GW-ROUTE-0198` | Catch-all `api-route` (POST /api/auth/revoke-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0198] | Critical | Untested |
| 199 | `GW-ROUTE-0199` | Catch-all `api-route` (POST /api/auth/revoke-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0199] | Major | Untested |
| 200 | `GW-ROUTE-0200` | Catch-all `api-route` (POST /api/auth/revoke-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0200] | Major | Untested |
| 201 | `GW-ROUTE-0201` | Catch-all `api-route` (POST /api/auth/logout) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0201] | Critical | Untested |
| 202 | `GW-ROUTE-0202` | Catch-all `api-route` (POST /api/auth/logout) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0202] | Critical | Untested |
| 203 | `GW-ROUTE-0203` | Catch-all `api-route` (POST /api/auth/logout) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0203] | Major | Untested |
| 204 | `GW-ROUTE-0204` | Catch-all `api-route` (POST /api/auth/logout) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0204] | Major | Untested |
| 205 | `GW-ROUTE-0205` | Catch-all `api-route` (GET /api/auth/me) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0205] | Critical | Untested |
| 206 | `GW-ROUTE-0206` | Catch-all `api-route` (GET /api/auth/me) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0206] | Critical | Untested |
| 207 | `GW-ROUTE-0207` | Catch-all `api-route` (GET /api/auth/me) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0207] | Major | Untested |
| 208 | `GW-ROUTE-0208` | Catch-all `api-route` (GET /api/auth/me) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0208] | Major | Untested |
| 209 | `GW-ROUTE-0209` | Catch-all `api-route` (GET /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0209] | Critical | Untested |
| 210 | `GW-ROUTE-0210` | Catch-all `api-route` (GET /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0210] | Critical | Untested |
| 211 | `GW-ROUTE-0211` | Catch-all `api-route` (GET /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0211] | Major | Untested |
| 212 | `GW-ROUTE-0212` | Catch-all `api-route` (GET /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0212] | Major | Untested |
| 213 | `GW-ROUTE-0213` | Catch-all `api-route` (PUT /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0213] | Critical | Untested |
| 214 | `GW-ROUTE-0214` | Catch-all `api-route` (PUT /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0214] | Critical | Untested |
| 215 | `GW-ROUTE-0215` | Catch-all `api-route` (PUT /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0215] | Major | Untested |
| 216 | `GW-ROUTE-0216` | Catch-all `api-route` (PUT /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0216] | Major | Untested |
| 217 | `GW-ROUTE-0217` | Catch-all `api-route` (PUT /api/users/change-password) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0217] | Critical | Untested |
| 218 | `GW-ROUTE-0218` | Catch-all `api-route` (PUT /api/users/change-password) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0218] | Critical | Untested |
| 219 | `GW-ROUTE-0219` | Catch-all `api-route` (PUT /api/users/change-password) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0219] | Major | Untested |
| 220 | `GW-ROUTE-0220` | Catch-all `api-route` (PUT /api/users/change-password) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0220] | Major | Untested |
| 221 | `GW-ROUTE-0221` | Catch-all `api-route` (POST /api/users/renew-subscription) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0221] | Critical | Untested |
| 222 | `GW-ROUTE-0222` | Catch-all `api-route` (POST /api/users/renew-subscription) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0222] | Critical | Untested |
| 223 | `GW-ROUTE-0223` | Catch-all `api-route` (POST /api/users/renew-subscription) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0223] | Major | Untested |
| 224 | `GW-ROUTE-0224` | Catch-all `api-route` (POST /api/users/renew-subscription) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0224] | Major | Untested |
| 225 | `GW-ROUTE-0225` | Catch-all `api-route` (GET /api/users) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0225] | Critical | Untested |
| 226 | `GW-ROUTE-0226` | Catch-all `api-route` (GET /api/users) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0226] | Critical | Untested |
| 227 | `GW-ROUTE-0227` | Catch-all `api-route` (GET /api/users) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0227] | Major | Untested |
| 228 | `GW-ROUTE-0228` | Catch-all `api-route` (GET /api/users) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0228] | Major | Untested |
| 229 | `GW-ROUTE-0229` | Catch-all `api-route` (POST /api/users/chefs) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0229] | Critical | Untested |
| 230 | `GW-ROUTE-0230` | Catch-all `api-route` (POST /api/users/chefs) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0230] | Critical | Untested |
| 231 | `GW-ROUTE-0231` | Catch-all `api-route` (POST /api/users/chefs) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0231] | Major | Untested |
| 232 | `GW-ROUTE-0232` | Catch-all `api-route` (POST /api/users/chefs) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0232] | Major | Untested |
| 233 | `GW-ROUTE-0233` | Catch-all `api-route` (PUT /api/users/2001/role) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0233] | Critical | Untested |
| 234 | `GW-ROUTE-0234` | Catch-all `api-route` (PUT /api/users/2001/role) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0234] | Critical | Untested |
| 235 | `GW-ROUTE-0235` | Catch-all `api-route` (PUT /api/users/2001/role) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0235] | Major | Untested |
| 236 | `GW-ROUTE-0236` | Catch-all `api-route` (PUT /api/users/2001/role) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0236] | Major | Untested |
| 237 | `GW-ROUTE-0237` | Catch-all `api-route` (GET /api/users/revenue) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0237] | Critical | Untested |
| 238 | `GW-ROUTE-0238` | Catch-all `api-route` (GET /api/users/revenue) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0238] | Critical | Untested |
| 239 | `GW-ROUTE-0239` | Catch-all `api-route` (GET /api/users/revenue) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0239] | Major | Untested |
| 240 | `GW-ROUTE-0240` | Catch-all `api-route` (GET /api/users/revenue) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0240] | Major | Untested |
| 241 | `GW-ROUTE-0241` | Cấu hình Production Docker DNS cho `backend-cluster` -> `http://backend:5000` [GW-ROUTE-0241] | Major | Untested |
| 242 | `GW-ROUTE-0242` | Cấu hình Development Localhost cho `backend-cluster` -> `http://localhost:5000` [GW-ROUTE-0242] | Major | Untested |
| 243 | `GW-ROUTE-0243` | Ghi đè địa chỉ `backend-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address` [GW-ROUTE-0243] | Major | Untested |
| 244 | `GW-ROUTE-0244` | Cấu hình Production Docker DNS cho `billing-cluster` -> `http://billing-service:5002` [GW-ROUTE-0244] | Major | Untested |
| 245 | `GW-ROUTE-0245` | Cấu hình Development Localhost cho `billing-cluster` -> `http://localhost:5002` [GW-ROUTE-0245] | Major | Untested |
| 246 | `GW-ROUTE-0246` | Ghi đè địa chỉ `billing-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address` [GW-ROUTE-0246] | Major | Untested |
| 247 | `GW-ROUTE-0247` | Cấu hình Production Docker DNS cho `catalog-cluster` -> `http://catalog-service:5003` [GW-ROUTE-0247] | Major | Untested |
| 248 | `GW-ROUTE-0248` | Cấu hình Development Localhost cho `catalog-cluster` -> `http://localhost:5003` [GW-ROUTE-0248] | Major | Untested |
| 249 | `GW-ROUTE-0249` | Ghi đè địa chỉ `catalog-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address` [GW-ROUTE-0249] | Major | Untested |
| 250 | `GW-ROUTE-0250` | Cấu hình Production Docker DNS cho `contest-cluster` -> `http://contest-service:5004` [GW-ROUTE-0250] | Major | Untested |
| 251 | `GW-ROUTE-0251` | Cấu hình Development Localhost cho `contest-cluster` -> `http://localhost:5004` [GW-ROUTE-0251] | Major | Untested |
| 252 | `GW-ROUTE-0252` | Ghi đè địa chỉ `contest-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address` [GW-ROUTE-0252] | Major | Untested |
| 253 | `GW-ROUTE-0253` | Cấu hình Production Docker DNS cho `payment-cluster` -> `http://payment-service:5005` [GW-ROUTE-0253] | Major | Untested |
| 254 | `GW-ROUTE-0254` | Cấu hình Development Localhost cho `payment-cluster` -> `http://localhost:5005` [GW-ROUTE-0254] | Major | Untested |
| 255 | `GW-ROUTE-0255` | Ghi đè địa chỉ `payment-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address` [GW-ROUTE-0255] | Major | Untested |
| 256 | `GW-ROUTE-0256` | Cấu hình Production Docker DNS cho `media-cluster` -> `http://media-service:5006` [GW-ROUTE-0256] | Major | Untested |
| 257 | `GW-ROUTE-0257` | Cấu hình Development Localhost cho `media-cluster` -> `http://localhost:5006` [GW-ROUTE-0257] | Major | Untested |
| 258 | `GW-ROUTE-0258` | Ghi đè địa chỉ `media-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__media-cluster__Destinations__primary__Address` [GW-ROUTE-0258] | Major | Untested |
| 259 | `GW-ROUTE-0259` | Cấu hình Production Docker DNS cho `notification-cluster` -> `http://notification-service:5007` [GW-ROUTE-0259] | Major | Untested |
| 260 | `GW-ROUTE-0260` | Cấu hình Development Localhost cho `notification-cluster` -> `http://localhost:5007` [GW-ROUTE-0260] | Major | Untested |
| 261 | `GW-ROUTE-0261` | Ghi đè địa chỉ `notification-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address` [GW-ROUTE-0261] | Major | Untested |
| 262 | `GW-ROUTE-0262` | Cấu hình Production Docker DNS cho `community-cluster` -> `http://community-service:5008` [GW-ROUTE-0262] | Major | Untested |
| 263 | `GW-ROUTE-0263` | Cấu hình Development Localhost cho `community-cluster` -> `http://localhost:5008` [GW-ROUTE-0263] | Major | Untested |
| 264 | `GW-ROUTE-0264` | Ghi đè địa chỉ `community-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__community-cluster__Destinations__primary__Address` [GW-ROUTE-0264] | Major | Untested |
| 265 | `GW-ROUTE-0265` | Giao thức HTTP & An toàn chuyển tiếp — Đính kèm tự động bộ header `X-Forwarded-For`, `X-Forwarded-Proto`, `X-Forwarded-Host` xuống microservice [GW-ROUTE-0265] | Major | Untested |
| 266 | `GW-ROUTE-0266` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phản hồi rỗng HTTP 204 No Content không tự chèn body thừa [GW-ROUTE-0266] | Major | Untested |
| 267 | `GW-ROUTE-0267` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header điều kiện cache `ETag` và `If-None-Match` -> HTTP 304 Not Modified [GW-ROUTE-0267] | Major | Untested |
| 268 | `GW-ROUTE-0268` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header `Location` khi upstream trả HTTP 201 Created sau khi tạo tài nguyên [GW-ROUTE-0268] | Major | Untested |
| 269 | `GW-ROUTE-0269` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: gzip` khi client gửi `Accept-Encoding: gzip` [GW-ROUTE-0269] | Minor | Untested |
| 270 | `GW-ROUTE-0270` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: br` (Brotli) [GW-ROUTE-0270] | Minor | Untested |
| 271 | `GW-ROUTE-0271` | Giao thức HTTP & An toàn chuyển tiếp — Truyền tải Chunked Transfer-Encoding cho phản hồi danh sách lớn mà không bị cắt giữa chừng [GW-ROUTE-0271] | Major | Untested |
| 272 | `GW-ROUTE-0272` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `HEAD` trên các tài nguyên đọc danh mục [GW-ROUTE-0272] | Minor | Untested |
| 273 | `GW-ROUTE-0273` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `PATCH` kèm JSON body một phần xuống `notification-cluster` [GW-ROUTE-0273] | Major | Untested |
| 274 | `GW-ROUTE-0274` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn UTF-8 tiếng Việt có dấu và ký tự đặc biệt trong JSON request body kích thước 256 KB [GW-ROUTE-0274] | Major | Untested |
| 275 | `GW-ROUTE-0275` | Giao thức HTTP & An toàn chuyển tiếp — Không tự bịa/tiêm header nội bộ `X-Service-Key` khi người dùng bên ngoài gọi `/api/payments/charge` qua Gateway [GW-ROUTE-0275] | Critical | Untested |
| 276 | `GW-ROUTE-0276` | Giao thức HTTP & An toàn chuyển tiếp — Không tự tiêm `X-Service-Key` khi người dùng ngoài gọi endpoint nội bộ trên `/api/subscriptions` [GW-ROUTE-0276] | Critical | Untested |
| 277 | `GW-ROUTE-0277` | Giao thức HTTP & An toàn chuyển tiếp — Chuyển tiếp `X-Service-Key` hợp lệ nếu caller nội bộ được phép đi qua Gateway trong môi trường kiểm thử tích hợp [GW-ROUTE-0277] | Minor | Untested |
| 278 | `GW-ROUTE-0278` | Giao thức HTTP & An toàn chuyển tiếp — Phân biệt rõ lỗi `404` từ `backend-cluster` (`/api/does-not-exist`) với `404` trực tiếp từ Gateway (`/outside-api-does-not-exist`) [GW-ROUTE-0278] | Critical | Untested |
| 279 | `GW-ROUTE-0279` | Giao thức HTTP & An toàn chuyển tiếp — Tự động nạp lại bảng định tuyến (Hot Reload) khi `IConfiguration` của `ReverseProxy` thay đổi lúc runtime [GW-ROUTE-0279] | Minor | Untested |
| 280 | `GW-ROUTE-0280` | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn mã trạng thái `429 Too Many Requests` và header `Retry-After` nếu upstream bật giới hạn tốc độ [GW-ROUTE-0280] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. GW-ROUTE-0001 — Route `api-route` (POST /api/auth/login) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0001 |
| 3 | **Tên kiểm thử** | Route `api-route` (POST /api/auth/login) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `api-route` (template `/api/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `POST /api/auth/login` sang `backend-cluster` (http://backend:5000) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 200 OK kèm JSON `{"route":"api-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `backend-cluster` nhận đúng 1 request `POST /api/auth/login` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `api-route`; Template: `/api/{**catch-all}`; Order: `0 (default)`; Request: `POST /api/auth/login`; Target Cluster: `backend-cluster` (`http://backend:5000` / Dev `http://localhost:5000`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `backend-cluster` được giữ nguyên trả về client; path downstream là `/api/auth/login` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:api-route -> Clusters:backend-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. GW-ROUTE-0002 — Route `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0002 |
| 3 | **Tên kiểm thử** | Route `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0002] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `backend-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `api-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `backend-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `api-route`; Request: `POST /api/auth/login`; Upstream `backend-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:api-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. GW-ROUTE-0003 — Route `api-route` (POST /api/auth/login) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0003 |
| 3 | **Tên kiểm thử** | Route `api-route` (POST /api/auth/login) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `api-route` khi đích `backend-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `backend-cluster` (http://backend:5000); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `api-route`; Request: `POST /api/auth/login`; Trạng thái `backend-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:backend-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. GW-ROUTE-0004 — Route `api-route` (POST /api/auth/login) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0004 |
| 3 | **Tên kiểm thử** | Route `api-route` (POST /api/auth/login) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0004] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `api-route` xuống `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `backend-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `api-route`; Request: `POST /api/auth/login` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (api-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. GW-ROUTE-0005 — Route `swagger-route` (GET /swagger/v1/swagger.json) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0005 |
| 3 | **Tên kiểm thử** | Route `swagger-route` (GET /swagger/v1/swagger.json) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `swagger-route` (template `/swagger/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /swagger/v1/swagger.json` sang `backend-cluster` (http://backend:5000) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 200 OK kèm JSON `{"route":"swagger-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /swagger/v1/swagger.json` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `backend-cluster` nhận đúng 1 request `GET /swagger/v1/swagger.json` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `swagger-route`; Template: `/swagger/{**catch-all}`; Order: `0 (default)`; Request: `GET /swagger/v1/swagger.json`; Target Cluster: `backend-cluster` (`http://backend:5000` / Dev `http://localhost:5000`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `backend-cluster` được giữ nguyên trả về client; path downstream là `/swagger/v1/swagger.json` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:swagger-route -> Clusters:backend-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. GW-ROUTE-0006 — Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0006 |
| 3 | **Tên kiểm thử** | Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0006] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `backend-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `swagger-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /swagger/v1/swagger.json` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `backend-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `swagger-route`; Request: `GET /swagger/v1/swagger.json`; Upstream `backend-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:swagger-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. GW-ROUTE-0007 — Route `swagger-route` (GET /swagger/v1/swagger.json) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0007 |
| 3 | **Tên kiểm thử** | Route `swagger-route` (GET /swagger/v1/swagger.json) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `swagger-route` khi đích `backend-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `backend-cluster` (http://backend:5000); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /swagger/v1/swagger.json` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `swagger-route`; Request: `GET /swagger/v1/swagger.json`; Trạng thái `backend-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:backend-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. GW-ROUTE-0008 — Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0008 |
| 3 | **Tên kiểm thử** | Route `swagger-route` (GET /swagger/v1/swagger.json) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0008] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `swagger-route` xuống `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /swagger/v1/swagger.json` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `backend-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `swagger-route`; Request: `GET /swagger/v1/swagger.json` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (swagger-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. GW-ROUTE-0009 — Route `signalr-route` (POST /hub/legacy/negotiate) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0009 |
| 3 | **Tên kiểm thử** | Route `signalr-route` (POST /hub/legacy/negotiate) — Chuyển tiếp thành công tới `backend-cluster` [GW-ROUTE-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `signalr-route` (template `/hub/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `POST /hub/legacy/negotiate` sang `backend-cluster` (http://backend:5000) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 200 OK kèm JSON `{"route":"signalr-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/legacy/negotiate` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `backend-cluster` nhận đúng 1 request `POST /hub/legacy/negotiate` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `signalr-route`; Template: `/hub/{**catch-all}`; Order: `0 (default)`; Request: `POST /hub/legacy/negotiate`; Target Cluster: `backend-cluster` (`http://backend:5000` / Dev `http://localhost:5000`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `backend-cluster` được giữ nguyên trả về client; path downstream là `/hub/legacy/negotiate` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:signalr-route -> Clusters:backend-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. GW-ROUTE-0010 — Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0010 |
| 3 | **Tên kiểm thử** | Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `backend-cluster` [GW-ROUTE-0010] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `backend-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `signalr-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/legacy/negotiate` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `backend-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `signalr-route`; Request: `POST /hub/legacy/negotiate`; Upstream `backend-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:signalr-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. GW-ROUTE-0011 — Route `signalr-route` (POST /hub/legacy/negotiate) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0011 |
| 3 | **Tên kiểm thử** | Route `signalr-route` (POST /hub/legacy/negotiate) — Xử lý an toàn 502 Bad Gateway khi `backend-cluster` ngừng phản hồi [GW-ROUTE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `signalr-route` khi đích `backend-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `backend-cluster` (http://backend:5000); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /hub/legacy/negotiate` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `signalr-route`; Request: `POST /hub/legacy/negotiate`; Trạng thái `backend-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:backend-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. GW-ROUTE-0012 — Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0012 |
| 3 | **Tên kiểm thử** | Route `signalr-route` (POST /hub/legacy/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `backend-cluster` [GW-ROUTE-0012] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `signalr-route` xuống `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /hub/legacy/negotiate` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `backend-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `signalr-route`; Request: `POST /hub/legacy/negotiate` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (signalr-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. GW-ROUTE-0013 — Route `notifications-route` (GET /api/notifications/summary) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0013 |
| 3 | **Tên kiểm thử** | Route `notifications-route` (GET /api/notifications/summary) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `notifications-route` (template `/api/notifications/{**catch-all}`, Order `-1`) định tuyến chính xác `GET /api/notifications/summary` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"notifications-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/notifications/summary` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `GET /api/notifications/summary` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `notifications-route`; Template: `/api/notifications/{**catch-all}`; Order: `-1`; Request: `GET /api/notifications/summary`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/api/notifications/summary` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:notifications-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. GW-ROUTE-0014 — Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0014 |
| 3 | **Tên kiểm thử** | Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0014] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `notifications-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/notifications/summary` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-route`; Request: `GET /api/notifications/summary`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:notifications-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. GW-ROUTE-0015 — Route `notifications-route` (GET /api/notifications/summary) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0015 |
| 3 | **Tên kiểm thử** | Route `notifications-route` (GET /api/notifications/summary) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `notifications-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/notifications/summary` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-route`; Request: `GET /api/notifications/summary`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. GW-ROUTE-0016 — Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0016 |
| 3 | **Tên kiểm thử** | Route `notifications-route` (GET /api/notifications/summary) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0016] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `notifications-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/notifications/summary` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-route`; Request: `GET /api/notifications/summary` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (notifications-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. GW-ROUTE-0017 — Route `notifications-root-route` (GET /api/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0017 |
| 3 | **Tên kiểm thử** | Route `notifications-root-route` (GET /api/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `notifications-root-route` (template `/api/notifications`, Order `-2`) định tuyến chính xác `GET /api/notifications` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"notifications-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/notifications` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `GET /api/notifications` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `notifications-root-route`; Template: `/api/notifications`; Order: `-2`; Request: `GET /api/notifications`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/api/notifications` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:notifications-root-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. GW-ROUTE-0018 — Route `notifications-root-route` (GET /api/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0018 |
| 3 | **Tên kiểm thử** | Route `notifications-root-route` (GET /api/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0018] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `notifications-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/notifications` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-root-route`; Request: `GET /api/notifications`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:notifications-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. GW-ROUTE-0019 — Route `notifications-root-route` (GET /api/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0019 |
| 3 | **Tên kiểm thử** | Route `notifications-root-route` (GET /api/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `notifications-root-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/notifications` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-root-route`; Request: `GET /api/notifications`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. GW-ROUTE-0020 — Route `notifications-root-route` (GET /api/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0020 |
| 3 | **Tên kiểm thử** | Route `notifications-root-route` (GET /api/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `notifications-root-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/notifications` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notifications-root-route`; Request: `GET /api/notifications` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (notifications-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. GW-ROUTE-0021 — Route `media-route` (POST /api/media/upload-ticket) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0021 |
| 3 | **Tên kiểm thử** | Route `media-route` (POST /api/media/upload-ticket) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `media-route` (template `/api/media/{**catch-all}`, Order `-1`) định tuyến chính xác `POST /api/media/upload-ticket` sang `media-cluster` (http://media-service:5006) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` trả HTTP 200 OK kèm JSON `{"route":"media-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `media-cluster` nhận đúng 1 request `POST /api/media/upload-ticket` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `media-route`; Template: `/api/media/{**catch-all}`; Order: `-1`; Request: `POST /api/media/upload-ticket`; Target Cluster: `media-cluster` (`http://media-service:5006` / Dev `http://localhost:5006`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `media-cluster` được giữ nguyên trả về client; path downstream là `/api/media/upload-ticket` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:media-route -> Clusters:media-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. GW-ROUTE-0022 — Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0022 |
| 3 | **Tên kiểm thử** | Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0022] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `media-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `media-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `media-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-route`; Request: `POST /api/media/upload-ticket`; Upstream `media-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:media-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. GW-ROUTE-0023 — Route `media-route` (POST /api/media/upload-ticket) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0023 |
| 3 | **Tên kiểm thử** | Route `media-route` (POST /api/media/upload-ticket) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `media-route` khi đích `media-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `media-cluster` (http://media-service:5006); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-route`; Request: `POST /api/media/upload-ticket`; Trạng thái `media-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:media-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. GW-ROUTE-0024 — Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0024 |
| 3 | **Tên kiểm thử** | Route `media-route` (POST /api/media/upload-ticket) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `media-route` xuống `media-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/media/upload-ticket` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `media-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-route`; Request: `POST /api/media/upload-ticket` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `media-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (media-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. GW-ROUTE-0025 — Route `media-root-route` (GET /api/media) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0025 |
| 3 | **Tên kiểm thử** | Route `media-root-route` (GET /api/media) — Chuyển tiếp thành công tới `media-cluster` [GW-ROUTE-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `media-root-route` (template `/api/media`, Order `-2`) định tuyến chính xác `GET /api/media` sang `media-cluster` (http://media-service:5006) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` trả HTTP 200 OK kèm JSON `{"route":"media-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/media` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `media-cluster` nhận đúng 1 request `GET /api/media` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `media-root-route`; Template: `/api/media`; Order: `-2`; Request: `GET /api/media`; Target Cluster: `media-cluster` (`http://media-service:5006` / Dev `http://localhost:5006`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `media-cluster` được giữ nguyên trả về client; path downstream là `/api/media` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:media-root-route -> Clusters:media-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. GW-ROUTE-0026 — Route `media-root-route` (GET /api/media) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0026 |
| 3 | **Tên kiểm thử** | Route `media-root-route` (GET /api/media) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `media-cluster` [GW-ROUTE-0026] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `media-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `media-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/media` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `media-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-root-route`; Request: `GET /api/media`; Upstream `media-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:media-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. GW-ROUTE-0027 — Route `media-root-route` (GET /api/media) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0027 |
| 3 | **Tên kiểm thử** | Route `media-root-route` (GET /api/media) — Xử lý an toàn 502 Bad Gateway khi `media-cluster` ngừng phản hồi [GW-ROUTE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `media-root-route` khi đích `media-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `media-cluster` (http://media-service:5006); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/media` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-root-route`; Request: `GET /api/media`; Trạng thái `media-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:media-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. GW-ROUTE-0028 — Route `media-root-route` (GET /api/media) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0028 |
| 3 | **Tên kiểm thử** | Route `media-root-route` (GET /api/media) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `media-cluster` [GW-ROUTE-0028] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `media-root-route` xuống `media-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `media-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/media` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `media-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `media-root-route`; Request: `GET /api/media` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `media-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (media-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. GW-ROUTE-0029 — Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0029 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `billing-subscriptions-route` (template `/api/subscriptions/{**catch-all}`, Order `-1`) định tuyến chính xác `POST /api/subscriptions/checkout` sang `billing-cluster` (http://billing-service:5002) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` trả HTTP 200 OK kèm JSON `{"route":"billing-subscriptions-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/subscriptions/checkout` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `billing-cluster` nhận đúng 1 request `POST /api/subscriptions/checkout` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `billing-subscriptions-route`; Template: `/api/subscriptions/{**catch-all}`; Order: `-1`; Request: `POST /api/subscriptions/checkout`; Target Cluster: `billing-cluster` (`http://billing-service:5002` / Dev `http://localhost:5002`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `billing-cluster` được giữ nguyên trả về client; path downstream là `/api/subscriptions/checkout` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:billing-subscriptions-route -> Clusters:billing-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. GW-ROUTE-0030 — Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0030 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0030] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `billing-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `billing-subscriptions-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/subscriptions/checkout` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `billing-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-route`; Request: `POST /api/subscriptions/checkout`; Upstream `billing-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:billing-subscriptions-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. GW-ROUTE-0031 — Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0031 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `billing-subscriptions-route` khi đích `billing-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `billing-cluster` (http://billing-service:5002); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/subscriptions/checkout` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-route`; Request: `POST /api/subscriptions/checkout`; Trạng thái `billing-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:billing-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. GW-ROUTE-0032 — Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0032 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-route` (POST /api/subscriptions/checkout) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0032] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `billing-subscriptions-route` xuống `billing-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/subscriptions/checkout` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `billing-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-route`; Request: `POST /api/subscriptions/checkout` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `billing-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (billing-subscriptions-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. GW-ROUTE-0033 — Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0033 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Chuyển tiếp thành công tới `billing-cluster` [GW-ROUTE-0033] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `billing-subscriptions-root-route` (template `/api/subscriptions`, Order `-2`) định tuyến chính xác `GET /api/subscriptions` sang `billing-cluster` (http://billing-service:5002) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` trả HTTP 200 OK kèm JSON `{"route":"billing-subscriptions-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `billing-cluster` nhận đúng 1 request `GET /api/subscriptions` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `billing-subscriptions-root-route`; Template: `/api/subscriptions`; Order: `-2`; Request: `GET /api/subscriptions`; Target Cluster: `billing-cluster` (`http://billing-service:5002` / Dev `http://localhost:5002`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `billing-cluster` được giữ nguyên trả về client; path downstream là `/api/subscriptions` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:billing-subscriptions-root-route -> Clusters:billing-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. GW-ROUTE-0034 — Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0034 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `billing-cluster` [GW-ROUTE-0034] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `billing-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `billing-subscriptions-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `billing-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-root-route`; Request: `GET /api/subscriptions`; Upstream `billing-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:billing-subscriptions-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. GW-ROUTE-0035 — Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0035 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Xử lý an toàn 502 Bad Gateway khi `billing-cluster` ngừng phản hồi [GW-ROUTE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `billing-subscriptions-root-route` khi đích `billing-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `billing-cluster` (http://billing-service:5002); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-root-route`; Request: `GET /api/subscriptions`; Trạng thái `billing-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:billing-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. GW-ROUTE-0036 — Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0036 |
| 3 | **Tên kiểm thử** | Route `billing-subscriptions-root-route` (GET /api/subscriptions) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `billing-cluster` [GW-ROUTE-0036] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `billing-subscriptions-root-route` xuống `billing-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `billing-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/subscriptions` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `billing-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-subscriptions-root-route`; Request: `GET /api/subscriptions` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `billing-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (billing-subscriptions-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. GW-ROUTE-0037 — Route `billing-payments-route` (POST /api/payments/charge) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0037 |
| 3 | **Tên kiểm thử** | Route `billing-payments-route` (POST /api/payments/charge) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `billing-payments-route` (template `/api/payments/{**catch-all}`, Order `-1`) định tuyến chính xác `POST /api/payments/charge` sang `payment-cluster` (http://payment-service:5005) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` trả HTTP 200 OK kèm JSON `{"route":"billing-payments-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/payments/charge` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `payment-cluster` nhận đúng 1 request `POST /api/payments/charge` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `billing-payments-route`; Template: `/api/payments/{**catch-all}`; Order: `-1`; Request: `POST /api/payments/charge`; Target Cluster: `payment-cluster` (`http://payment-service:5005` / Dev `http://localhost:5005`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `payment-cluster` được giữ nguyên trả về client; path downstream là `/api/payments/charge` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:billing-payments-route -> Clusters:payment-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. GW-ROUTE-0038 — Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0038 |
| 3 | **Tên kiểm thử** | Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0038] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `payment-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `billing-payments-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/payments/charge` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `payment-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-route`; Request: `POST /api/payments/charge`; Upstream `payment-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:billing-payments-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. GW-ROUTE-0039 — Route `billing-payments-route` (POST /api/payments/charge) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0039 |
| 3 | **Tên kiểm thử** | Route `billing-payments-route` (POST /api/payments/charge) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `billing-payments-route` khi đích `payment-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `payment-cluster` (http://payment-service:5005); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/payments/charge` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-route`; Request: `POST /api/payments/charge`; Trạng thái `payment-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:payment-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. GW-ROUTE-0040 — Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0040 |
| 3 | **Tên kiểm thử** | Route `billing-payments-route` (POST /api/payments/charge) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0040] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `billing-payments-route` xuống `payment-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/payments/charge` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `payment-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-route`; Request: `POST /api/payments/charge` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `payment-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (billing-payments-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. GW-ROUTE-0041 — Route `billing-payments-root-route` (GET /api/payments) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0041 |
| 3 | **Tên kiểm thử** | Route `billing-payments-root-route` (GET /api/payments) — Chuyển tiếp thành công tới `payment-cluster` [GW-ROUTE-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `billing-payments-root-route` (template `/api/payments`, Order `-2`) định tuyến chính xác `GET /api/payments` sang `payment-cluster` (http://payment-service:5005) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` trả HTTP 200 OK kèm JSON `{"route":"billing-payments-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `payment-cluster` nhận đúng 1 request `GET /api/payments` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `billing-payments-root-route`; Template: `/api/payments`; Order: `-2`; Request: `GET /api/payments`; Target Cluster: `payment-cluster` (`http://payment-service:5005` / Dev `http://localhost:5005`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `payment-cluster` được giữ nguyên trả về client; path downstream là `/api/payments` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:billing-payments-root-route -> Clusters:payment-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. GW-ROUTE-0042 — Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0042 |
| 3 | **Tên kiểm thử** | Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `payment-cluster` [GW-ROUTE-0042] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `payment-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `billing-payments-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `payment-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-root-route`; Request: `GET /api/payments`; Upstream `payment-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:billing-payments-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. GW-ROUTE-0043 — Route `billing-payments-root-route` (GET /api/payments) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0043 |
| 3 | **Tên kiểm thử** | Route `billing-payments-root-route` (GET /api/payments) — Xử lý an toàn 502 Bad Gateway khi `payment-cluster` ngừng phản hồi [GW-ROUTE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `billing-payments-root-route` khi đích `payment-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `payment-cluster` (http://payment-service:5005); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-root-route`; Request: `GET /api/payments`; Trạng thái `payment-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:payment-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. GW-ROUTE-0044 — Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0044 |
| 3 | **Tên kiểm thử** | Route `billing-payments-root-route` (GET /api/payments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `payment-cluster` [GW-ROUTE-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `billing-payments-root-route` xuống `payment-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `payment-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `payment-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `billing-payments-root-route`; Request: `GET /api/payments` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `payment-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (billing-payments-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. GW-ROUTE-0045 — Route `contests-route` (GET /api/contests/3001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0045 |
| 3 | **Tên kiểm thử** | Route `contests-route` (GET /api/contests/3001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `contests-route` (template `/api/contests/{**catch-all}`, Order `-1`) định tuyến chính xác `GET /api/contests/3001` sang `contest-cluster` (http://contest-service:5004) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 200 OK kèm JSON `{"route":"contests-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/contests/3001` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `contest-cluster` nhận đúng 1 request `GET /api/contests/3001` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `contests-route`; Template: `/api/contests/{**catch-all}`; Order: `-1`; Request: `GET /api/contests/3001`; Target Cluster: `contest-cluster` (`http://contest-service:5004` / Dev `http://localhost:5004`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `contest-cluster` được giữ nguyên trả về client; path downstream là `/api/contests/3001` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:contests-route -> Clusters:contest-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. GW-ROUTE-0046 — Route `contests-route` (GET /api/contests/3001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0046 |
| 3 | **Tên kiểm thử** | Route `contests-route` (GET /api/contests/3001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0046] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `contest-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `contests-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/contests/3001` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `contest-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-route`; Request: `GET /api/contests/3001`; Upstream `contest-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:contests-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. GW-ROUTE-0047 — Route `contests-route` (GET /api/contests/3001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0047 |
| 3 | **Tên kiểm thử** | Route `contests-route` (GET /api/contests/3001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `contests-route` khi đích `contest-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `contest-cluster` (http://contest-service:5004); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/contests/3001` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-route`; Request: `GET /api/contests/3001`; Trạng thái `contest-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:contest-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. GW-ROUTE-0048 — Route `contests-route` (GET /api/contests/3001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0048 |
| 3 | **Tên kiểm thử** | Route `contests-route` (GET /api/contests/3001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `contests-route` xuống `contest-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/contests/3001` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `contest-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-route`; Request: `GET /api/contests/3001` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `contest-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (contests-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. GW-ROUTE-0049 — Route `contests-root-route` (GET /api/contests) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0049 |
| 3 | **Tên kiểm thử** | Route `contests-root-route` (GET /api/contests) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `contests-root-route` (template `/api/contests`, Order `-2`) định tuyến chính xác `GET /api/contests` sang `contest-cluster` (http://contest-service:5004) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 200 OK kèm JSON `{"route":"contests-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `contest-cluster` nhận đúng 1 request `GET /api/contests` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `contests-root-route`; Template: `/api/contests`; Order: `-2`; Request: `GET /api/contests`; Target Cluster: `contest-cluster` (`http://contest-service:5004` / Dev `http://localhost:5004`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `contest-cluster` được giữ nguyên trả về client; path downstream là `/api/contests` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:contests-root-route -> Clusters:contest-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. GW-ROUTE-0050 — Route `contests-root-route` (GET /api/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0050 |
| 3 | **Tên kiểm thử** | Route `contests-root-route` (GET /api/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0050] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `contest-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `contests-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `contest-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-root-route`; Request: `GET /api/contests`; Upstream `contest-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:contests-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. GW-ROUTE-0051 — Route `contests-root-route` (GET /api/contests) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0051 |
| 3 | **Tên kiểm thử** | Route `contests-root-route` (GET /api/contests) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `contests-root-route` khi đích `contest-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `contest-cluster` (http://contest-service:5004); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-root-route`; Request: `GET /api/contests`; Trạng thái `contest-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:contest-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. GW-ROUTE-0052 — Route `contests-root-route` (GET /api/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0052 |
| 3 | **Tên kiểm thử** | Route `contests-root-route` (GET /api/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `contests-root-route` xuống `contest-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/contests` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `contest-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contests-root-route`; Request: `GET /api/contests` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `contest-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (contests-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. GW-ROUTE-0053 — Route `announcements-route` (DELETE /api/announcements/5001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0053 |
| 3 | **Tên kiểm thử** | Route `announcements-route` (DELETE /api/announcements/5001) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `announcements-route` (template `/api/announcements/{**catch-all}`, Order `-1`) định tuyến chính xác `DELETE /api/announcements/5001` sang `contest-cluster` (http://contest-service:5004) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 200 OK kèm JSON `{"route":"announcements-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/announcements/5001` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `contest-cluster` nhận đúng 1 request `DELETE /api/announcements/5001` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `announcements-route`; Template: `/api/announcements/{**catch-all}`; Order: `-1`; Request: `DELETE /api/announcements/5001`; Target Cluster: `contest-cluster` (`http://contest-service:5004` / Dev `http://localhost:5004`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `contest-cluster` được giữ nguyên trả về client; path downstream là `/api/announcements/5001` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:announcements-route -> Clusters:contest-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. GW-ROUTE-0054 — Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0054 |
| 3 | **Tên kiểm thử** | Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0054] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `contest-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `announcements-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/announcements/5001` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `contest-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-route`; Request: `DELETE /api/announcements/5001`; Upstream `contest-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:announcements-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. GW-ROUTE-0055 — Route `announcements-route` (DELETE /api/announcements/5001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0055 |
| 3 | **Tên kiểm thử** | Route `announcements-route` (DELETE /api/announcements/5001) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `announcements-route` khi đích `contest-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `contest-cluster` (http://contest-service:5004); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `DELETE /api/announcements/5001` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-route`; Request: `DELETE /api/announcements/5001`; Trạng thái `contest-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:contest-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. GW-ROUTE-0056 — Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0056 |
| 3 | **Tên kiểm thử** | Route `announcements-route` (DELETE /api/announcements/5001) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `announcements-route` xuống `contest-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `DELETE /api/announcements/5001` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `contest-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-route`; Request: `DELETE /api/announcements/5001` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `contest-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (announcements-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. GW-ROUTE-0057 — Route `announcements-root-route` (GET /api/announcements) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0057 |
| 3 | **Tên kiểm thử** | Route `announcements-root-route` (GET /api/announcements) — Chuyển tiếp thành công tới `contest-cluster` [GW-ROUTE-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `announcements-root-route` (template `/api/announcements`, Order `-2`) định tuyến chính xác `GET /api/announcements` sang `contest-cluster` (http://contest-service:5004) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 200 OK kèm JSON `{"route":"announcements-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/announcements` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `contest-cluster` nhận đúng 1 request `GET /api/announcements` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `announcements-root-route`; Template: `/api/announcements`; Order: `-2`; Request: `GET /api/announcements`; Target Cluster: `contest-cluster` (`http://contest-service:5004` / Dev `http://localhost:5004`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `contest-cluster` được giữ nguyên trả về client; path downstream là `/api/announcements` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:announcements-root-route -> Clusters:contest-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. GW-ROUTE-0058 — Route `announcements-root-route` (GET /api/announcements) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0058 |
| 3 | **Tên kiểm thử** | Route `announcements-root-route` (GET /api/announcements) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `contest-cluster` [GW-ROUTE-0058] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `contest-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `announcements-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/announcements` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `contest-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-root-route`; Request: `GET /api/announcements`; Upstream `contest-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:announcements-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. GW-ROUTE-0059 — Route `announcements-root-route` (GET /api/announcements) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0059 |
| 3 | **Tên kiểm thử** | Route `announcements-root-route` (GET /api/announcements) — Xử lý an toàn 502 Bad Gateway khi `contest-cluster` ngừng phản hồi [GW-ROUTE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `announcements-root-route` khi đích `contest-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `contest-cluster` (http://contest-service:5004); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/announcements` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-root-route`; Request: `GET /api/announcements`; Trạng thái `contest-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:contest-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. GW-ROUTE-0060 — Route `announcements-root-route` (GET /api/announcements) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0060 |
| 3 | **Tên kiểm thử** | Route `announcements-root-route` (GET /api/announcements) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `contest-cluster` [GW-ROUTE-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `announcements-root-route` xuống `contest-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/announcements` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `contest-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `announcements-root-route`; Request: `GET /api/announcements` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `contest-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (announcements-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. GW-ROUTE-0061 — Route `feedbacks-route` (GET /api/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0061 |
| 3 | **Tên kiểm thử** | Route `feedbacks-route` (GET /api/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `feedbacks-route` (template `/api/feedbacks/{**catch-all}`, Order `-1`) định tuyến chính xác `GET /api/feedbacks/paged` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"feedbacks-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `GET /api/feedbacks/paged` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `feedbacks-route`; Template: `/api/feedbacks/{**catch-all}`; Order: `-1`; Request: `GET /api/feedbacks/paged`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/feedbacks/paged` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:feedbacks-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. GW-ROUTE-0062 — Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0062 |
| 3 | **Tên kiểm thử** | Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0062] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `feedbacks-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-route`; Request: `GET /api/feedbacks/paged`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:feedbacks-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. GW-ROUTE-0063 — Route `feedbacks-route` (GET /api/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0063 |
| 3 | **Tên kiểm thử** | Route `feedbacks-route` (GET /api/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `feedbacks-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-route`; Request: `GET /api/feedbacks/paged`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. GW-ROUTE-0064 — Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0064 |
| 3 | **Tên kiểm thử** | Route `feedbacks-route` (GET /api/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `feedbacks-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/feedbacks/paged` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-route`; Request: `GET /api/feedbacks/paged` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (feedbacks-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. GW-ROUTE-0065 — Route `feedbacks-root-route` (POST /api/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0065 |
| 3 | **Tên kiểm thử** | Route `feedbacks-root-route` (POST /api/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `feedbacks-root-route` (template `/api/feedbacks`, Order `-2`) định tuyến chính xác `POST /api/feedbacks` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"feedbacks-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/feedbacks` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `POST /api/feedbacks` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `feedbacks-root-route`; Template: `/api/feedbacks`; Order: `-2`; Request: `POST /api/feedbacks`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/feedbacks` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:feedbacks-root-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. GW-ROUTE-0066 — Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0066 |
| 3 | **Tên kiểm thử** | Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0066] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `feedbacks-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/feedbacks` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-root-route`; Request: `POST /api/feedbacks`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:feedbacks-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. GW-ROUTE-0067 — Route `feedbacks-root-route` (POST /api/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0067 |
| 3 | **Tên kiểm thử** | Route `feedbacks-root-route` (POST /api/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `feedbacks-root-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/feedbacks` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-root-route`; Request: `POST /api/feedbacks`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. GW-ROUTE-0068 — Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0068 |
| 3 | **Tên kiểm thử** | Route `feedbacks-root-route` (POST /api/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `feedbacks-root-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/feedbacks` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `feedbacks-root-route`; Request: `POST /api/feedbacks` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (feedbacks-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. GW-ROUTE-0069 — Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0069 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-feedbacks-route` (template `/api/v1/feedbacks/{**catch-all}`, Order `-1`) định tuyến chính xác `GET /api/v1/feedbacks/paged` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-feedbacks-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/feedbacks/paged` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `GET /api/v1/feedbacks/paged` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-feedbacks-route`; Template: `/api/v1/feedbacks/{**catch-all}`; Order: `-1`; Request: `GET /api/v1/feedbacks/paged`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/feedbacks/paged` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-feedbacks-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. GW-ROUTE-0070 — Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0070 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0070] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-feedbacks-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/feedbacks/paged` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-route`; Request: `GET /api/v1/feedbacks/paged`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-feedbacks-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. GW-ROUTE-0071 — Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0071 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-feedbacks-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/feedbacks/paged` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-route`; Request: `GET /api/v1/feedbacks/paged`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. GW-ROUTE-0072 — Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0072 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-route` (GET /api/v1/feedbacks/paged) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-feedbacks-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/feedbacks/paged` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-route`; Request: `GET /api/v1/feedbacks/paged` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-feedbacks-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. GW-ROUTE-0073 — Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0073 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-feedbacks-root-route` (template `/api/v1/feedbacks`, Order `-2`) định tuyến chính xác `POST /api/v1/feedbacks` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-feedbacks-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/v1/feedbacks` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `POST /api/v1/feedbacks` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-feedbacks-root-route`; Template: `/api/v1/feedbacks`; Order: `-2`; Request: `POST /api/v1/feedbacks`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/feedbacks` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-feedbacks-root-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. GW-ROUTE-0074 — Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0074 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0074] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-feedbacks-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/v1/feedbacks` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-root-route`; Request: `POST /api/v1/feedbacks`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-feedbacks-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. GW-ROUTE-0075 — Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0075 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-feedbacks-root-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/v1/feedbacks` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-root-route`; Request: `POST /api/v1/feedbacks`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. GW-ROUTE-0076 — Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0076 |
| 3 | **Tên kiểm thử** | Route `versioned-feedbacks-root-route` (POST /api/v1/feedbacks) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-feedbacks-root-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/v1/feedbacks` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-feedbacks-root-route`; Request: `POST /api/v1/feedbacks` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-feedbacks-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. GW-ROUTE-0077 — Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0077 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipe-comments-route` (template `/api/recipes/{recipeId:int}/comments/{**catch-all}`, Order `-1`) định tuyến chính xác `DELETE /api/recipes/501/comments/99` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipe-comments-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `DELETE /api/recipes/501/comments/99` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipe-comments-route`; Template: `/api/recipes/{recipeId:int}/comments/{**catch-all}`; Order: `-1`; Request: `DELETE /api/recipes/501/comments/99`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/501/comments/99` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipe-comments-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. GW-ROUTE-0078 — Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0078 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0078] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipe-comments-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-route`; Request: `DELETE /api/recipes/501/comments/99`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipe-comments-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. GW-ROUTE-0079 — Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0079 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipe-comments-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `DELETE /api/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-route`; Request: `DELETE /api/recipes/501/comments/99`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. GW-ROUTE-0080 — Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0080 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-route` (DELETE /api/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipe-comments-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `DELETE /api/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-route`; Request: `DELETE /api/recipes/501/comments/99` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipe-comments-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. GW-ROUTE-0081 — Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0081 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipe-comments-root-route` (template `/api/recipes/{recipeId:int}/comments`, Order `-2`) định tuyến chính xác `GET /api/recipes/501/comments` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipe-comments-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501/comments` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `GET /api/recipes/501/comments` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipe-comments-root-route`; Template: `/api/recipes/{recipeId:int}/comments`; Order: `-2`; Request: `GET /api/recipes/501/comments`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/501/comments` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipe-comments-root-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. GW-ROUTE-0082 — Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0082 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0082] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipe-comments-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501/comments` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-root-route`; Request: `GET /api/recipes/501/comments`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipe-comments-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. GW-ROUTE-0083 — Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0083 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipe-comments-root-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/recipes/501/comments` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-root-route`; Request: `GET /api/recipes/501/comments`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. GW-ROUTE-0084 — Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0084 |
| 3 | **Tên kiểm thử** | Route `recipe-comments-root-route` (GET /api/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipe-comments-root-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/recipes/501/comments` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-comments-root-route`; Request: `GET /api/recipes/501/comments` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipe-comments-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. GW-ROUTE-0085 — Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0085 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0085] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-recipe-comments-route` (template `/api/v1/recipes/{recipeId:int}/comments/{**catch-all}`, Order `-1`) định tuyến chính xác `DELETE /api/v1/recipes/501/comments/99` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-recipe-comments-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/v1/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `DELETE /api/v1/recipes/501/comments/99` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-recipe-comments-route`; Template: `/api/v1/recipes/{recipeId:int}/comments/{**catch-all}`; Order: `-1`; Request: `DELETE /api/v1/recipes/501/comments/99`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/recipes/501/comments/99` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-recipe-comments-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. GW-ROUTE-0086 — Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0086 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0086] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-recipe-comments-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `DELETE /api/v1/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-route`; Request: `DELETE /api/v1/recipes/501/comments/99`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-recipe-comments-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. GW-ROUTE-0087 — Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0087 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-recipe-comments-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `DELETE /api/v1/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-route`; Request: `DELETE /api/v1/recipes/501/comments/99`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. GW-ROUTE-0088 — Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0088 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-route` (DELETE /api/v1/recipes/501/comments/99) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-recipe-comments-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `DELETE /api/v1/recipes/501/comments/99` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-route`; Request: `DELETE /api/v1/recipes/501/comments/99` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-recipe-comments-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. GW-ROUTE-0089 — Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0089 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-recipe-comments-root-route` (template `/api/v1/recipes/{recipeId:int}/comments`, Order `-2`) định tuyến chính xác `POST /api/v1/recipes/501/comments` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-recipe-comments-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/v1/recipes/501/comments` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `POST /api/v1/recipes/501/comments` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-recipe-comments-root-route`; Template: `/api/v1/recipes/{recipeId:int}/comments`; Order: `-2`; Request: `POST /api/v1/recipes/501/comments`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/recipes/501/comments` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-recipe-comments-root-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. GW-ROUTE-0090 — Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0090 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0090] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-recipe-comments-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/v1/recipes/501/comments` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-root-route`; Request: `POST /api/v1/recipes/501/comments`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-recipe-comments-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. GW-ROUTE-0091 — Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0091 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-recipe-comments-root-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/v1/recipes/501/comments` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-root-route`; Request: `POST /api/v1/recipes/501/comments`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. GW-ROUTE-0092 — Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0092 |
| 3 | **Tên kiểm thử** | Route `versioned-recipe-comments-root-route` (POST /api/v1/recipes/501/comments) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0092] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-recipe-comments-root-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/v1/recipes/501/comments` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipe-comments-root-route`; Request: `POST /api/v1/recipes/501/comments` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-recipe-comments-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. GW-ROUTE-0093 — Route `recipe-share-route` (POST /api/recipes/501/share) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0093 |
| 3 | **Tên kiểm thử** | Route `recipe-share-route` (POST /api/recipes/501/share) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0093] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipe-share-route` (template `/api/recipes/{recipeId:int}/share`, Order `-1`) định tuyến chính xác `POST /api/recipes/501/share` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipe-share-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/recipes/501/share` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `POST /api/recipes/501/share` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipe-share-route`; Template: `/api/recipes/{recipeId:int}/share`; Order: `-1`; Request: `POST /api/recipes/501/share`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/501/share` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipe-share-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. GW-ROUTE-0094 — Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0094 |
| 3 | **Tên kiểm thử** | Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0094] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipe-share-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/recipes/501/share` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-route`; Request: `POST /api/recipes/501/share`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipe-share-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. GW-ROUTE-0095 — Route `recipe-share-route` (POST /api/recipes/501/share) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0095 |
| 3 | **Tên kiểm thử** | Route `recipe-share-route` (POST /api/recipes/501/share) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipe-share-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/recipes/501/share` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-route`; Request: `POST /api/recipes/501/share`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. GW-ROUTE-0096 — Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0096 |
| 3 | **Tên kiểm thử** | Route `recipe-share-route` (POST /api/recipes/501/share) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0096] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipe-share-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/recipes/501/share` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-route`; Request: `POST /api/recipes/501/share` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipe-share-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. GW-ROUTE-0097 — Route `recipe-shares-route` (GET /api/recipes/501/shares) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0097 |
| 3 | **Tên kiểm thử** | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0097] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipe-shares-route` (template `/api/recipes/{recipeId:int}/shares`, Order `-1`) định tuyến chính xác `GET /api/recipes/501/shares` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipe-shares-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501/shares` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `GET /api/recipes/501/shares` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipe-shares-route`; Template: `/api/recipes/{recipeId:int}/shares`; Order: `-1`; Request: `GET /api/recipes/501/shares`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/501/shares` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipe-shares-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. GW-ROUTE-0098 — Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0098 |
| 3 | **Tên kiểm thử** | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0098] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipe-shares-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501/shares` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-shares-route`; Request: `GET /api/recipes/501/shares`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipe-shares-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. GW-ROUTE-0099 — Route `recipe-shares-route` (GET /api/recipes/501/shares) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0099 |
| 3 | **Tên kiểm thử** | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipe-shares-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/recipes/501/shares` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-shares-route`; Request: `GET /api/recipes/501/shares`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. GW-ROUTE-0100 — Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0100 |
| 3 | **Tên kiểm thử** | Route `recipe-shares-route` (GET /api/recipes/501/shares) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0100] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipe-shares-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/recipes/501/shares` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-shares-route`; Request: `GET /api/recipes/501/shares` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipe-shares-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. GW-ROUTE-0101 — Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0101 |
| 3 | **Tên kiểm thử** | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Chuyển tiếp thành công tới `community-cluster` [GW-ROUTE-0101] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipe-share-counts-route` (template `/api/recipes/share-counts`, Order `-2`) định tuyến chính xác `POST /api/recipes/share-counts` sang `community-cluster` (http://community-service:5008) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipe-share-counts-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/recipes/share-counts` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `community-cluster` nhận đúng 1 request `POST /api/recipes/share-counts` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipe-share-counts-route`; Template: `/api/recipes/share-counts`; Order: `-2`; Request: `POST /api/recipes/share-counts`; Target Cluster: `community-cluster` (`http://community-service:5008` / Dev `http://localhost:5008`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `community-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/share-counts` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipe-share-counts-route -> Clusters:community-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. GW-ROUTE-0102 — Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0102 |
| 3 | **Tên kiểm thử** | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `community-cluster` [GW-ROUTE-0102] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `community-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipe-share-counts-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /api/recipes/share-counts` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `community-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-counts-route`; Request: `POST /api/recipes/share-counts`; Upstream `community-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipe-share-counts-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. GW-ROUTE-0103 — Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0103 |
| 3 | **Tên kiểm thử** | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Xử lý an toàn 502 Bad Gateway khi `community-cluster` ngừng phản hồi [GW-ROUTE-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipe-share-counts-route` khi đích `community-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `community-cluster` (http://community-service:5008); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /api/recipes/share-counts` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-counts-route`; Request: `POST /api/recipes/share-counts`; Trạng thái `community-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. GW-ROUTE-0104 — Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0104 |
| 3 | **Tên kiểm thử** | Route `recipe-share-counts-route` (POST /api/recipes/share-counts) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `community-cluster` [GW-ROUTE-0104] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipe-share-counts-route` xuống `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `community-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /api/recipes/share-counts` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `community-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipe-share-counts-route`; Request: `POST /api/recipes/share-counts` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `community-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipe-share-counts-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. GW-ROUTE-0105 — Route `notification-hub-route` (POST /hub/notifications/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0105 |
| 3 | **Tên kiểm thử** | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0105] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `notification-hub-route` (template `/hub/notifications/{**catch-all}`, Order `-1`) định tuyến chính xác `POST /hub/notifications/negotiate` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"notification-hub-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/notifications/negotiate` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `POST /hub/notifications/negotiate` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `notification-hub-route`; Template: `/hub/notifications/{**catch-all}`; Order: `-1`; Request: `POST /hub/notifications/negotiate`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/hub/notifications/negotiate` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:notification-hub-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. GW-ROUTE-0106 — Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0106 |
| 3 | **Tên kiểm thử** | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0106] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `notification-hub-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/notifications/negotiate` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-route`; Request: `POST /hub/notifications/negotiate`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:notification-hub-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. GW-ROUTE-0107 — Route `notification-hub-route` (POST /hub/notifications/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0107 |
| 3 | **Tên kiểm thử** | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `notification-hub-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /hub/notifications/negotiate` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-route`; Request: `POST /hub/notifications/negotiate`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. GW-ROUTE-0108 — Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0108 |
| 3 | **Tên kiểm thử** | Route `notification-hub-route` (POST /hub/notifications/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0108] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `notification-hub-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /hub/notifications/negotiate` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-route`; Request: `POST /hub/notifications/negotiate` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (notification-hub-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. GW-ROUTE-0109 — Route `notification-hub-root-route` (GET /hub/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0109 |
| 3 | **Tên kiểm thử** | Route `notification-hub-root-route` (GET /hub/notifications) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0109] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `notification-hub-root-route` (template `/hub/notifications`, Order `-2`) định tuyến chính xác `GET /hub/notifications` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"notification-hub-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `GET /hub/notifications` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `notification-hub-root-route`; Template: `/hub/notifications`; Order: `-2`; Request: `GET /hub/notifications`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/hub/notifications` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:notification-hub-root-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. GW-ROUTE-0110 — Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0110 |
| 3 | **Tên kiểm thử** | Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0110] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `notification-hub-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-root-route`; Request: `GET /hub/notifications`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:notification-hub-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. GW-ROUTE-0111 — Route `notification-hub-root-route` (GET /hub/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0111 |
| 3 | **Tên kiểm thử** | Route `notification-hub-root-route` (GET /hub/notifications) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `notification-hub-root-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-root-route`; Request: `GET /hub/notifications`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. GW-ROUTE-0112 — Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0112 |
| 3 | **Tên kiểm thử** | Route `notification-hub-root-route` (GET /hub/notifications) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `notification-hub-root-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /hub/notifications` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `notification-hub-root-route`; Request: `GET /hub/notifications` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (notification-hub-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. GW-ROUTE-0113 — Route `contest-hub-route` (POST /hub/contests/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0113 |
| 3 | **Tên kiểm thử** | Route `contest-hub-route` (POST /hub/contests/negotiate) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `contest-hub-route` (template `/hub/contests/{**catch-all}`, Order `-1`) định tuyến chính xác `POST /hub/contests/negotiate` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"contest-hub-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/contests/negotiate` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `POST /hub/contests/negotiate` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `contest-hub-route`; Template: `/hub/contests/{**catch-all}`; Order: `-1`; Request: `POST /hub/contests/negotiate`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/hub/contests/negotiate` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:contest-hub-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. GW-ROUTE-0114 — Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0114 |
| 3 | **Tên kiểm thử** | Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0114] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `contest-hub-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `POST /hub/contests/negotiate` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-route`; Request: `POST /hub/contests/negotiate`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:contest-hub-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. GW-ROUTE-0115 — Route `contest-hub-route` (POST /hub/contests/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0115 |
| 3 | **Tên kiểm thử** | Route `contest-hub-route` (POST /hub/contests/negotiate) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `contest-hub-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `POST /hub/contests/negotiate` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-route`; Request: `POST /hub/contests/negotiate`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. GW-ROUTE-0116 — Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0116 |
| 3 | **Tên kiểm thử** | Route `contest-hub-route` (POST /hub/contests/negotiate) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `contest-hub-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `POST /hub/contests/negotiate` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-route`; Request: `POST /hub/contests/negotiate` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (contest-hub-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. GW-ROUTE-0117 — Route `contest-hub-root-route` (GET /hub/contests) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0117 |
| 3 | **Tên kiểm thử** | Route `contest-hub-root-route` (GET /hub/contests) — Chuyển tiếp thành công tới `notification-cluster` [GW-ROUTE-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `contest-hub-root-route` (template `/hub/contests`, Order `-2`) định tuyến chính xác `GET /hub/contests` sang `notification-cluster` (http://notification-service:5007) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 200 OK kèm JSON `{"route":"contest-hub-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /hub/contests` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `notification-cluster` nhận đúng 1 request `GET /hub/contests` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `contest-hub-root-route`; Template: `/hub/contests`; Order: `-2`; Request: `GET /hub/contests`; Target Cluster: `notification-cluster` (`http://notification-service:5007` / Dev `http://localhost:5007`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `notification-cluster` được giữ nguyên trả về client; path downstream là `/hub/contests` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:contest-hub-root-route -> Clusters:notification-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. GW-ROUTE-0118 — Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0118 |
| 3 | **Tên kiểm thử** | Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `notification-cluster` [GW-ROUTE-0118] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `notification-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `contest-hub-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /hub/contests` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `notification-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-root-route`; Request: `GET /hub/contests`; Upstream `notification-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:contest-hub-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. GW-ROUTE-0119 — Route `contest-hub-root-route` (GET /hub/contests) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0119 |
| 3 | **Tên kiểm thử** | Route `contest-hub-root-route` (GET /hub/contests) — Xử lý an toàn 502 Bad Gateway khi `notification-cluster` ngừng phản hồi [GW-ROUTE-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `contest-hub-root-route` khi đích `notification-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `notification-cluster` (http://notification-service:5007); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /hub/contests` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-root-route`; Request: `GET /hub/contests`; Trạng thái `notification-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. GW-ROUTE-0120 — Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0120 |
| 3 | **Tên kiểm thử** | Route `contest-hub-root-route` (GET /hub/contests) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `notification-cluster` [GW-ROUTE-0120] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `contest-hub-root-route` xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `notification-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /hub/contests` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `notification-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `contest-hub-root-route`; Request: `GET /hub/contests` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (contest-hub-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. GW-ROUTE-0121 — Route `recipes-route` (GET /api/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0121 |
| 3 | **Tên kiểm thử** | Route `recipes-route` (GET /api/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipes-route` (template `/api/recipes/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/recipes/501` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipes-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/recipes/501` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipes-route`; Template: `/api/recipes/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/recipes/501`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes/501` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipes-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. GW-ROUTE-0122 — Route `recipes-route` (GET /api/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0122 |
| 3 | **Tên kiểm thử** | Route `recipes-route` (GET /api/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0122] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipes-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes/501` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-route`; Request: `GET /api/recipes/501`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipes-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. GW-ROUTE-0123 — Route `recipes-route` (GET /api/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0123 |
| 3 | **Tên kiểm thử** | Route `recipes-route` (GET /api/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipes-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/recipes/501` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-route`; Request: `GET /api/recipes/501`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. GW-ROUTE-0124 — Route `recipes-route` (GET /api/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0124 |
| 3 | **Tên kiểm thử** | Route `recipes-route` (GET /api/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipes-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/recipes/501` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-route`; Request: `GET /api/recipes/501` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipes-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. GW-ROUTE-0125 — Route `recipes-root-route` (GET /api/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0125 |
| 3 | **Tên kiểm thử** | Route `recipes-root-route` (GET /api/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `recipes-root-route` (template `/api/recipes`, Order `-2`) định tuyến chính xác `GET /api/recipes` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"recipes-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/recipes` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `recipes-root-route`; Template: `/api/recipes`; Order: `-2`; Request: `GET /api/recipes`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/recipes` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:recipes-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. GW-ROUTE-0126 — Route `recipes-root-route` (GET /api/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0126 |
| 3 | **Tên kiểm thử** | Route `recipes-root-route` (GET /api/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0126] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `recipes-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-root-route`; Request: `GET /api/recipes`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:recipes-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. GW-ROUTE-0127 — Route `recipes-root-route` (GET /api/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0127 |
| 3 | **Tên kiểm thử** | Route `recipes-root-route` (GET /api/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `recipes-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-root-route`; Request: `GET /api/recipes`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. GW-ROUTE-0128 — Route `recipes-root-route` (GET /api/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0128 |
| 3 | **Tên kiểm thử** | Route `recipes-root-route` (GET /api/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `recipes-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `recipes-root-route`; Request: `GET /api/recipes` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (recipes-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. GW-ROUTE-0129 — Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0129 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-recipes-route` (template `/api/v1/recipes/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/v1/recipes/501` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-recipes-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/recipes/501` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/recipes/501` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-recipes-route`; Template: `/api/v1/recipes/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/v1/recipes/501`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/recipes/501` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-recipes-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. GW-ROUTE-0130 — Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0130 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0130] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-recipes-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/recipes/501` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-route`; Request: `GET /api/v1/recipes/501`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-recipes-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. GW-ROUTE-0131 — Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0131 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-recipes-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/recipes/501` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-route`; Request: `GET /api/v1/recipes/501`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. GW-ROUTE-0132 — Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0132 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-route` (GET /api/v1/recipes/501) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-recipes-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/recipes/501` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-route`; Request: `GET /api/v1/recipes/501` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-recipes-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. GW-ROUTE-0133 — Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0133 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-recipes-root-route` (template `/api/v1/recipes`, Order `-2`) định tuyến chính xác `GET /api/v1/recipes` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-recipes-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/recipes` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/recipes` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-recipes-root-route`; Template: `/api/v1/recipes`; Order: `-2`; Request: `GET /api/v1/recipes`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/recipes` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-recipes-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. GW-ROUTE-0134 — Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0134 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0134] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-recipes-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/recipes` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-root-route`; Request: `GET /api/v1/recipes`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-recipes-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. GW-ROUTE-0135 — Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0135 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-recipes-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/recipes` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-root-route`; Request: `GET /api/v1/recipes`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. GW-ROUTE-0136 — Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0136 |
| 3 | **Tên kiểm thử** | Route `versioned-recipes-root-route` (GET /api/v1/recipes) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0136] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-recipes-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/recipes` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-recipes-root-route`; Request: `GET /api/v1/recipes` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-recipes-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. GW-ROUTE-0137 — Route `tips-route` (GET /api/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0137 |
| 3 | **Tên kiểm thử** | Route `tips-route` (GET /api/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0137] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `tips-route` (template `/api/tips/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/tips/701` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"tips-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/tips/701` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/tips/701` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `tips-route`; Template: `/api/tips/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/tips/701`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/tips/701` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:tips-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. GW-ROUTE-0138 — Route `tips-route` (GET /api/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0138 |
| 3 | **Tên kiểm thử** | Route `tips-route` (GET /api/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0138] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `tips-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/tips/701` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-route`; Request: `GET /api/tips/701`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:tips-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. GW-ROUTE-0139 — Route `tips-route` (GET /api/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0139 |
| 3 | **Tên kiểm thử** | Route `tips-route` (GET /api/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `tips-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/tips/701` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-route`; Request: `GET /api/tips/701`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. GW-ROUTE-0140 — Route `tips-route` (GET /api/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0140 |
| 3 | **Tên kiểm thử** | Route `tips-route` (GET /api/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0140] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `tips-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/tips/701` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-route`; Request: `GET /api/tips/701` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (tips-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. GW-ROUTE-0141 — Route `tips-root-route` (GET /api/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0141 |
| 3 | **Tên kiểm thử** | Route `tips-root-route` (GET /api/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0141] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `tips-root-route` (template `/api/tips`, Order `-2`) định tuyến chính xác `GET /api/tips` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"tips-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/tips` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/tips` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `tips-root-route`; Template: `/api/tips`; Order: `-2`; Request: `GET /api/tips`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/tips` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:tips-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. GW-ROUTE-0142 — Route `tips-root-route` (GET /api/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0142 |
| 3 | **Tên kiểm thử** | Route `tips-root-route` (GET /api/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0142] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `tips-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/tips` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-root-route`; Request: `GET /api/tips`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:tips-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. GW-ROUTE-0143 — Route `tips-root-route` (GET /api/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0143 |
| 3 | **Tên kiểm thử** | Route `tips-root-route` (GET /api/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `tips-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/tips` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-root-route`; Request: `GET /api/tips`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. GW-ROUTE-0144 — Route `tips-root-route` (GET /api/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0144 |
| 3 | **Tên kiểm thử** | Route `tips-root-route` (GET /api/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0144] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `tips-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/tips` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `tips-root-route`; Request: `GET /api/tips` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (tips-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. GW-ROUTE-0145 — Route `versioned-tips-route` (GET /api/v1/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0145 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-route` (GET /api/v1/tips/701) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0145] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-tips-route` (template `/api/v1/tips/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/v1/tips/701` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-tips-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/tips/701` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/tips/701` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-tips-route`; Template: `/api/v1/tips/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/v1/tips/701`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/tips/701` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-tips-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. GW-ROUTE-0146 — Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0146 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0146] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-tips-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/tips/701` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-route`; Request: `GET /api/v1/tips/701`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-tips-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. GW-ROUTE-0147 — Route `versioned-tips-route` (GET /api/v1/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0147 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-route` (GET /api/v1/tips/701) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-tips-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/tips/701` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-route`; Request: `GET /api/v1/tips/701`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. GW-ROUTE-0148 — Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0148 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-route` (GET /api/v1/tips/701) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0148] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-tips-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/tips/701` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-route`; Request: `GET /api/v1/tips/701` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-tips-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. GW-ROUTE-0149 — Route `versioned-tips-root-route` (GET /api/v1/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0149 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-root-route` (GET /api/v1/tips) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0149] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-tips-root-route` (template `/api/v1/tips`, Order `-2`) định tuyến chính xác `GET /api/v1/tips` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-tips-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/tips` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/tips` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-tips-root-route`; Template: `/api/v1/tips`; Order: `-2`; Request: `GET /api/v1/tips`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/tips` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-tips-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. GW-ROUTE-0150 — Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0150 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0150] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-tips-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/tips` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-root-route`; Request: `GET /api/v1/tips`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-tips-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. GW-ROUTE-0151 — Route `versioned-tips-root-route` (GET /api/v1/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0151 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-root-route` (GET /api/v1/tips) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-tips-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/tips` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-root-route`; Request: `GET /api/v1/tips`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. GW-ROUTE-0152 — Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0152 |
| 3 | **Tên kiểm thử** | Route `versioned-tips-root-route` (GET /api/v1/tips) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0152] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-tips-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/tips` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-tips-root-route`; Request: `GET /api/v1/tips` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-tips-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. GW-ROUTE-0153 — Route `categories-route` (GET /api/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0153 |
| 3 | **Tên kiểm thử** | Route `categories-route` (GET /api/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0153] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `categories-route` (template `/api/categories/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/categories/3` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"categories-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/categories/3` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/categories/3` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `categories-route`; Template: `/api/categories/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/categories/3`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/categories/3` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:categories-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. GW-ROUTE-0154 — Route `categories-route` (GET /api/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0154 |
| 3 | **Tên kiểm thử** | Route `categories-route` (GET /api/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0154] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `categories-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/categories/3` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-route`; Request: `GET /api/categories/3`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:categories-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. GW-ROUTE-0155 — Route `categories-route` (GET /api/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0155 |
| 3 | **Tên kiểm thử** | Route `categories-route` (GET /api/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `categories-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/categories/3` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-route`; Request: `GET /api/categories/3`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. GW-ROUTE-0156 — Route `categories-route` (GET /api/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0156 |
| 3 | **Tên kiểm thử** | Route `categories-route` (GET /api/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0156] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `categories-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/categories/3` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-route`; Request: `GET /api/categories/3` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (categories-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. GW-ROUTE-0157 — Route `categories-root-route` (GET /api/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0157 |
| 3 | **Tên kiểm thử** | Route `categories-root-route` (GET /api/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0157] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `categories-root-route` (template `/api/categories`, Order `-2`) định tuyến chính xác `GET /api/categories` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"categories-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/categories` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `categories-root-route`; Template: `/api/categories`; Order: `-2`; Request: `GET /api/categories`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/categories` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:categories-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. GW-ROUTE-0158 — Route `categories-root-route` (GET /api/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0158 |
| 3 | **Tên kiểm thử** | Route `categories-root-route` (GET /api/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0158] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `categories-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-root-route`; Request: `GET /api/categories`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:categories-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. GW-ROUTE-0159 — Route `categories-root-route` (GET /api/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0159 |
| 3 | **Tên kiểm thử** | Route `categories-root-route` (GET /api/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `categories-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-root-route`; Request: `GET /api/categories`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. GW-ROUTE-0160 — Route `categories-root-route` (GET /api/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0160 |
| 3 | **Tên kiểm thử** | Route `categories-root-route` (GET /api/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0160] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `categories-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `categories-root-route`; Request: `GET /api/categories` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (categories-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. GW-ROUTE-0161 — Route `versioned-categories-route` (GET /api/v1/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0161 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-route` (GET /api/v1/categories/3) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0161] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-categories-route` (template `/api/v1/categories/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/v1/categories/3` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-categories-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/categories/3` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/categories/3` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-categories-route`; Template: `/api/v1/categories/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/v1/categories/3`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/categories/3` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-categories-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. GW-ROUTE-0162 — Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0162 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0162] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-categories-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/categories/3` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-route`; Request: `GET /api/v1/categories/3`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-categories-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. GW-ROUTE-0163 — Route `versioned-categories-route` (GET /api/v1/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0163 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-route` (GET /api/v1/categories/3) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-categories-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/categories/3` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-route`; Request: `GET /api/v1/categories/3`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. GW-ROUTE-0164 — Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0164 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-route` (GET /api/v1/categories/3) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0164] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-categories-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/categories/3` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-route`; Request: `GET /api/v1/categories/3` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-categories-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. GW-ROUTE-0165 — Route `versioned-categories-root-route` (GET /api/v1/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0165 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-root-route` (GET /api/v1/categories) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0165] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-categories-root-route` (template `/api/v1/categories`, Order `-2`) định tuyến chính xác `GET /api/v1/categories` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-categories-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/categories` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/categories` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-categories-root-route`; Template: `/api/v1/categories`; Order: `-2`; Request: `GET /api/v1/categories`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/categories` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-categories-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. GW-ROUTE-0166 — Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0166 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0166] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-categories-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/categories` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-root-route`; Request: `GET /api/v1/categories`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-categories-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. GW-ROUTE-0167 — Route `versioned-categories-root-route` (GET /api/v1/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0167 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-root-route` (GET /api/v1/categories) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-categories-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/categories` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-root-route`; Request: `GET /api/v1/categories`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. GW-ROUTE-0168 — Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0168 |
| 3 | **Tên kiểm thử** | Route `versioned-categories-root-route` (GET /api/v1/categories) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0168] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-categories-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/categories` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-categories-root-route`; Request: `GET /api/v1/categories` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-categories-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. GW-ROUTE-0169 — Route `faqs-route` (GET /api/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0169 |
| 3 | **Tên kiểm thử** | Route `faqs-route` (GET /api/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0169] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `faqs-route` (template `/api/faqs/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/faqs/1` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"faqs-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/faqs/1` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/faqs/1` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `faqs-route`; Template: `/api/faqs/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/faqs/1`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/faqs/1` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:faqs-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. GW-ROUTE-0170 — Route `faqs-route` (GET /api/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0170 |
| 3 | **Tên kiểm thử** | Route `faqs-route` (GET /api/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0170] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `faqs-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/faqs/1` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-route`; Request: `GET /api/faqs/1`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:faqs-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. GW-ROUTE-0171 — Route `faqs-route` (GET /api/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0171 |
| 3 | **Tên kiểm thử** | Route `faqs-route` (GET /api/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `faqs-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/faqs/1` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-route`; Request: `GET /api/faqs/1`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. GW-ROUTE-0172 — Route `faqs-route` (GET /api/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0172 |
| 3 | **Tên kiểm thử** | Route `faqs-route` (GET /api/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0172] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `faqs-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/faqs/1` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-route`; Request: `GET /api/faqs/1` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (faqs-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. GW-ROUTE-0173 — Route `faqs-root-route` (GET /api/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0173 |
| 3 | **Tên kiểm thử** | Route `faqs-root-route` (GET /api/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0173] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `faqs-root-route` (template `/api/faqs`, Order `-2`) định tuyến chính xác `GET /api/faqs` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"faqs-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/faqs` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/faqs` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `faqs-root-route`; Template: `/api/faqs`; Order: `-2`; Request: `GET /api/faqs`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/faqs` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:faqs-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. GW-ROUTE-0174 — Route `faqs-root-route` (GET /api/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0174 |
| 3 | **Tên kiểm thử** | Route `faqs-root-route` (GET /api/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0174] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `faqs-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/faqs` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-root-route`; Request: `GET /api/faqs`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:faqs-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. GW-ROUTE-0175 — Route `faqs-root-route` (GET /api/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0175 |
| 3 | **Tên kiểm thử** | Route `faqs-root-route` (GET /api/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `faqs-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/faqs` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-root-route`; Request: `GET /api/faqs`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. GW-ROUTE-0176 — Route `faqs-root-route` (GET /api/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0176 |
| 3 | **Tên kiểm thử** | Route `faqs-root-route` (GET /api/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0176] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `faqs-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/faqs` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `faqs-root-route`; Request: `GET /api/faqs` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (faqs-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. GW-ROUTE-0177 — Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0177 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0177] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-faqs-route` (template `/api/v1/faqs/{**catch-all}`, Order `0 (default)`) định tuyến chính xác `GET /api/v1/faqs/1` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-faqs-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/faqs/1` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/faqs/1` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-faqs-route`; Template: `/api/v1/faqs/{**catch-all}`; Order: `0 (default)`; Request: `GET /api/v1/faqs/1`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/faqs/1` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-faqs-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. GW-ROUTE-0178 — Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0178 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0178] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-faqs-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/faqs/1` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-route`; Request: `GET /api/v1/faqs/1`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-faqs-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. GW-ROUTE-0179 — Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0179 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-faqs-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/faqs/1` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-route`; Request: `GET /api/v1/faqs/1`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. GW-ROUTE-0180 — Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0180 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-route` (GET /api/v1/faqs/1) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0180] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-faqs-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/faqs/1` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-route`; Request: `GET /api/v1/faqs/1` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-faqs-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 181. GW-ROUTE-0181 — Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0181 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Chuyển tiếp thành công tới `catalog-cluster` [GW-ROUTE-0181] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP route `versioned-faqs-root-route` (template `/api/v1/faqs`, Order `-2`) định tuyến chính xác `GET /api/v1/faqs` sang `catalog-cluster` (http://catalog-service:5003) và không gửi nhầm sang 7 cluster còn lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 200 OK kèm JSON `{"route":"versioned-faqs-root-route","ok":true}`; 7 cluster khác gắn bẫy cảnh báo nếu bị gọi nhầm. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/faqs` qua Gateway kèm dữ liệu/header: Header `Accept: application/json`; JSON body hợp lệ nếu là POST/PUT/PATCH. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận `catalog-cluster` nhận đúng 1 request `GET /api/v1/faqs` và 7 cluster còn lại nhận 0 request. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | YARP RouteId: `versioned-faqs-root-route`; Template: `/api/v1/faqs`; Order: `-2`; Request: `GET /api/v1/faqs`; Target Cluster: `catalog-cluster` (`http://catalog-service:5003` / Dev `http://localhost:5003`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; body JSON từ `catalog-cluster` được giữ nguyên trả về client; path downstream là `/api/v1/faqs` không bị cắt hoặc viết lại sai; 7 cluster khác không bị gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (ReverseProxy:Routes:versioned-faqs-root-route -> Clusters:catalog-cluster); gateway/Program.cs (MapReverseProxy). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 182. GW-ROUTE-0182 — Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0182 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn mã lỗi nghiệp vụ 4xx và JSON body từ `catalog-cluster` [GW-ROUTE-0182] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khi `catalog-cluster` trả lỗi nghiệp vụ/validation HTTP 400/404 kèm `ApiResponse`, Gateway chuyển tiếp nguyên trạng về client trên route `versioned-faqs-root-route` mà không nuốt body lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` trả HTTP 400 Bad Request kèm JSON `{"success":false,"message":"Downstream validation failed"}`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>. 3) Gửi `GET /api/v1/faqs` qua Gateway kèm dữ liệu/header: Payload kiểm thử lỗi validation. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: So sánh byte-for-byte JSON lỗi từ `catalog-cluster` với body mà client nhận qua Gateway. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-root-route`; Request: `GET /api/v1/faqs`; Upstream `catalog-cluster` trả `400 Bad Request` JSON. |
| 8 | **Kết quả mong đợi** | Client nhận đúng HTTP 400 Bad Request và nguyên vẹn JSON `{"success":false,"message":"Downstream validation failed"}` cùng `Content-Type: application/json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Routes:versioned-faqs-root-route); YARP HTTP response passthrough. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 183. GW-ROUTE-0183 — Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0183 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Xử lý an toàn 502 Bad Gateway khi `catalog-cluster` ngừng phản hồi [GW-ROUTE-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng chịu lỗi trên `versioned-faqs-root-route` khi đích `catalog-cluster` đóng cổng TCP (Connection Refused): trả mã lỗi proxy chuẩn và không lộ stack trace hay địa chỉ nội bộ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Dừng listener của `catalog-cluster` (http://catalog-service:5003); 7 cluster khác vẫn hoạt động bình thường. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không gửi Authorization (hoặc Bearer hợp lệ). 3) Gửi `GET /api/v1/faqs` qua Gateway kèm dữ liệu/header: Request chuẩn. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra mã HTTP 502 từ YARP và xác nhận body/header không rò rỉ thông tin nhạy cảm nội bộ. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-root-route`; Request: `GET /api/v1/faqs`; Trạng thái `catalog-cluster`: Connection Refused. |
| 8 | **Kết quả mong đợi** | Gateway trả HTTP 502 Bad Gateway trong thời gian giới hạn; không văng unhandled exception làm sập tiến trình Gateway và không lộ secret/stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); YARP Forwarder error handling. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 184. GW-ROUTE-0184 — Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0184 |
| 3 | **Tên kiểm thử** | Route `versioned-faqs-root-route` (GET /api/v1/faqs) — Bảo toàn header `X-Correlation-Id`, `Idempotency-Key` và `Authorization` tới `catalog-cluster` [GW-ROUTE-0184] |
| 4 | **Mô tả kiểm thử** | Xác minh YARP giữ nguyên các header nghiệp vụ quan trọng (`Authorization`, `Idempotency-Key`, `Accept-Language`) khi đi qua `versioned-faqs-root-route` xuống `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `catalog-cluster` echo lại toàn bộ request headers nhận được. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Authorization: Bearer <JWT hợp lệ UserId=2001>. 3) Gửi `GET /api/v1/faqs` qua Gateway kèm dữ liệu/header: Headers: `Idempotency-Key: idem-qa-001`, `X-Correlation-Id: corr-qa-001`, `Accept-Language: vi-VN`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra request đến `catalog-cluster` có đủ cả 3 header gốc cùng bộ `X-User-*` do Gateway gắn thêm. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | RouteId: `versioned-faqs-root-route`; Request: `GET /api/v1/faqs` kèm `Idempotency-Key`, `X-Correlation-Id`, `Accept-Language` và `Authorization`. |
| 8 | **Kết quả mong đợi** | `catalog-cluster` nhận nguyên vẹn `Authorization`, `Idempotency-Key='idem-qa-001'`, `X-Correlation-Id='corr-qa-001'`, `Accept-Language='vi-VN'` cùng `X-User-Id='2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Middlewares/GatewayTokenPropagationMiddleware.cs; gateway/appsettings.json (versioned-faqs-root-route). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 185. GW-ROUTE-0185 — Catch-all `api-route` (POST /api/auth/register) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0185 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/register) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng ký tài khoản mới + thanh toán gói` (`POST /api/auth/register`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/register` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/register` (Đăng ký tài khoản mới + thanh toán gói); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 186. GW-ROUTE-0186 — Catch-all `api-route` (POST /api/auth/register) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0186 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/register) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng ký tài khoản mới + thanh toán gói` (`POST /api/auth/register`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/register` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/register` (Đăng ký tài khoản mới + thanh toán gói); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 187. GW-ROUTE-0187 — Catch-all `api-route` (POST /api/auth/register) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0187 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/register) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng ký tài khoản mới + thanh toán gói` (`POST /api/auth/register`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/register` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/register` (Đăng ký tài khoản mới + thanh toán gói); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 188. GW-ROUTE-0188 — Catch-all `api-route` (POST /api/auth/register) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0188 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/register) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng ký tài khoản mới + thanh toán gói` (`POST /api/auth/register`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/register` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/register` (Đăng ký tài khoản mới + thanh toán gói); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 189. GW-ROUTE-0189 — Catch-all `api-route` (POST /api/auth/login) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0189 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/login) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng nhập cấp JWT + HttpOnly refresh cookie` (`POST /api/auth/login`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/login` (Đăng nhập cấp JWT + HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 190. GW-ROUTE-0190 — Catch-all `api-route` (POST /api/auth/login) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0190 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/login) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng nhập cấp JWT + HttpOnly refresh cookie` (`POST /api/auth/login`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/login` (Đăng nhập cấp JWT + HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 191. GW-ROUTE-0191 — Catch-all `api-route` (POST /api/auth/login) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0191 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/login) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng nhập cấp JWT + HttpOnly refresh cookie` (`POST /api/auth/login`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/login` (Đăng nhập cấp JWT + HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 192. GW-ROUTE-0192 — Catch-all `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0192 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/login) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng nhập cấp JWT + HttpOnly refresh cookie` (`POST /api/auth/login`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/login` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/login` (Đăng nhập cấp JWT + HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 193. GW-ROUTE-0193 — Catch-all `api-route` (POST /api/auth/refresh-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0193 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/refresh-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xoay vòng refresh token qua cookie `/api/auth`` (`POST /api/auth/refresh-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/refresh-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/refresh-token` (Xoay vòng refresh token qua cookie `/api/auth`); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 194. GW-ROUTE-0194 — Catch-all `api-route` (POST /api/auth/refresh-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0194 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/refresh-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xoay vòng refresh token qua cookie `/api/auth`` (`POST /api/auth/refresh-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/refresh-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/refresh-token` (Xoay vòng refresh token qua cookie `/api/auth`); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 195. GW-ROUTE-0195 — Catch-all `api-route` (POST /api/auth/refresh-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0195 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/refresh-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xoay vòng refresh token qua cookie `/api/auth`` (`POST /api/auth/refresh-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/refresh-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/refresh-token` (Xoay vòng refresh token qua cookie `/api/auth`); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 196. GW-ROUTE-0196 — Catch-all `api-route` (POST /api/auth/refresh-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0196 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/refresh-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xoay vòng refresh token qua cookie `/api/auth`` (`POST /api/auth/refresh-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/refresh-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/refresh-token` (Xoay vòng refresh token qua cookie `/api/auth`); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 197. GW-ROUTE-0197 — Catch-all `api-route` (POST /api/auth/revoke-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0197 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/revoke-token) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Thu hồi refresh token đang hoạt động` (`POST /api/auth/revoke-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/revoke-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/revoke-token` (Thu hồi refresh token đang hoạt động); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 198. GW-ROUTE-0198 — Catch-all `api-route` (POST /api/auth/revoke-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0198 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/revoke-token) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Thu hồi refresh token đang hoạt động` (`POST /api/auth/revoke-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/revoke-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/revoke-token` (Thu hồi refresh token đang hoạt động); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 199. GW-ROUTE-0199 — Catch-all `api-route` (POST /api/auth/revoke-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0199 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/revoke-token) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Thu hồi refresh token đang hoạt động` (`POST /api/auth/revoke-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/revoke-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/revoke-token` (Thu hồi refresh token đang hoạt động); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 200. GW-ROUTE-0200 — Catch-all `api-route` (POST /api/auth/revoke-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0200 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/revoke-token) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Thu hồi refresh token đang hoạt động` (`POST /api/auth/revoke-token`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/revoke-token` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/revoke-token` (Thu hồi refresh token đang hoạt động); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 201. GW-ROUTE-0201 — Catch-all `api-route` (POST /api/auth/logout) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0201 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/logout) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0201] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng xuất và xóa HttpOnly refresh cookie` (`POST /api/auth/logout`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/logout` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/logout` (Đăng xuất và xóa HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 202. GW-ROUTE-0202 — Catch-all `api-route` (POST /api/auth/logout) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0202 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/logout) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0202] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng xuất và xóa HttpOnly refresh cookie` (`POST /api/auth/logout`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/logout` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/logout` (Đăng xuất và xóa HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 203. GW-ROUTE-0203 — Catch-all `api-route` (POST /api/auth/logout) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0203 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/logout) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0203] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng xuất và xóa HttpOnly refresh cookie` (`POST /api/auth/logout`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/logout` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/logout` (Đăng xuất và xóa HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 204. GW-ROUTE-0204 — Catch-all `api-route` (POST /api/auth/logout) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0204 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/auth/logout) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0204] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đăng xuất và xóa HttpOnly refresh cookie` (`POST /api/auth/logout`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/auth/logout` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/auth/logout` (Đăng xuất và xóa HttpOnly refresh cookie); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 205. GW-ROUTE-0205 — Catch-all `api-route` (GET /api/auth/me) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0205 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/auth/me) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0205] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Lấy thông tin tài khoản hiện tại từ JWT` (`GET /api/auth/me`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/auth/me` (Lấy thông tin tài khoản hiện tại từ JWT); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 206. GW-ROUTE-0206 — Catch-all `api-route` (GET /api/auth/me) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0206 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/auth/me) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0206] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Lấy thông tin tài khoản hiện tại từ JWT` (`GET /api/auth/me`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/auth/me` (Lấy thông tin tài khoản hiện tại từ JWT); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 207. GW-ROUTE-0207 — Catch-all `api-route` (GET /api/auth/me) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0207 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/auth/me) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0207] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Lấy thông tin tài khoản hiện tại từ JWT` (`GET /api/auth/me`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/auth/me` (Lấy thông tin tài khoản hiện tại từ JWT); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 208. GW-ROUTE-0208 — Catch-all `api-route` (GET /api/auth/me) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0208 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/auth/me) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0208] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Lấy thông tin tài khoản hiện tại từ JWT` (`GET /api/auth/me`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/auth/me` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/auth/me` (Lấy thông tin tài khoản hiện tại từ JWT); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 209. GW-ROUTE-0209 — Catch-all `api-route` (GET /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0209 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0209] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xem hồ sơ cá nhân` (`GET /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/profile` (Xem hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 210. GW-ROUTE-0210 — Catch-all `api-route` (GET /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0210 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0210] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xem hồ sơ cá nhân` (`GET /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/profile` (Xem hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 211. GW-ROUTE-0211 — Catch-all `api-route` (GET /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0211 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0211] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xem hồ sơ cá nhân` (`GET /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/profile` (Xem hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 212. GW-ROUTE-0212 — Catch-all `api-route` (GET /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0212 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0212] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Xem hồ sơ cá nhân` (`GET /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/profile` (Xem hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 213. GW-ROUTE-0213 — Catch-all `api-route` (PUT /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0213 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/profile) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0213] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Cập nhật hồ sơ cá nhân` (`PUT /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/profile` (Cập nhật hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 214. GW-ROUTE-0214 — Catch-all `api-route` (PUT /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0214 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/profile) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0214] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Cập nhật hồ sơ cá nhân` (`PUT /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/profile` (Cập nhật hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 215. GW-ROUTE-0215 — Catch-all `api-route` (PUT /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0215 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/profile) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0215] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Cập nhật hồ sơ cá nhân` (`PUT /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/profile` (Cập nhật hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 216. GW-ROUTE-0216 — Catch-all `api-route` (PUT /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0216 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/profile) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0216] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Cập nhật hồ sơ cá nhân` (`PUT /api/users/profile`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/profile` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/profile` (Cập nhật hồ sơ cá nhân); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 217. GW-ROUTE-0217 — Catch-all `api-route` (PUT /api/users/change-password) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0217 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/change-password) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0217] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đổi mật khẩu tài khoản` (`PUT /api/users/change-password`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/change-password` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/change-password` (Đổi mật khẩu tài khoản); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 218. GW-ROUTE-0218 — Catch-all `api-route` (PUT /api/users/change-password) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0218 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/change-password) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0218] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đổi mật khẩu tài khoản` (`PUT /api/users/change-password`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/change-password` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/change-password` (Đổi mật khẩu tài khoản); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 219. GW-ROUTE-0219 — Catch-all `api-route` (PUT /api/users/change-password) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0219 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/change-password) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0219] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đổi mật khẩu tài khoản` (`PUT /api/users/change-password`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/change-password` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/change-password` (Đổi mật khẩu tài khoản); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 220. GW-ROUTE-0220 — Catch-all `api-route` (PUT /api/users/change-password) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0220 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/change-password) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0220] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Đổi mật khẩu tài khoản` (`PUT /api/users/change-password`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/change-password` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/change-password` (Đổi mật khẩu tài khoản); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 221. GW-ROUTE-0221 — Catch-all `api-route` (POST /api/users/renew-subscription) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0221 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/renew-subscription) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0221] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Gia hạn gói hội viên VIP` (`POST /api/users/renew-subscription`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/renew-subscription` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/renew-subscription` (Gia hạn gói hội viên VIP); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 222. GW-ROUTE-0222 — Catch-all `api-route` (POST /api/users/renew-subscription) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0222 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/renew-subscription) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0222] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Gia hạn gói hội viên VIP` (`POST /api/users/renew-subscription`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/renew-subscription` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/renew-subscription` (Gia hạn gói hội viên VIP); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 223. GW-ROUTE-0223 — Catch-all `api-route` (POST /api/users/renew-subscription) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0223 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/renew-subscription) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0223] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Gia hạn gói hội viên VIP` (`POST /api/users/renew-subscription`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/renew-subscription` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/renew-subscription` (Gia hạn gói hội viên VIP); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 224. GW-ROUTE-0224 — Catch-all `api-route` (POST /api/users/renew-subscription) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0224 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/renew-subscription) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0224] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Gia hạn gói hội viên VIP` (`POST /api/users/renew-subscription`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/renew-subscription` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/renew-subscription` (Gia hạn gói hội viên VIP); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 225. GW-ROUTE-0225 — Catch-all `api-route` (GET /api/users) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0225 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0225] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin lấy danh sách người dùng` (`GET /api/users`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users` (Admin lấy danh sách người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 226. GW-ROUTE-0226 — Catch-all `api-route` (GET /api/users) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0226 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0226] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin lấy danh sách người dùng` (`GET /api/users`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users` (Admin lấy danh sách người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 227. GW-ROUTE-0227 — Catch-all `api-route` (GET /api/users) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0227 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0227] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin lấy danh sách người dùng` (`GET /api/users`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users` (Admin lấy danh sách người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 228. GW-ROUTE-0228 — Catch-all `api-route` (GET /api/users) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0228 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0228] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin lấy danh sách người dùng` (`GET /api/users`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users` (Admin lấy danh sách người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 229. GW-ROUTE-0229 — Catch-all `api-route` (POST /api/users/chefs) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0229 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/chefs) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0229] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin tạo tài khoản Chef mới` (`POST /api/users/chefs`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/chefs` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/chefs` (Admin tạo tài khoản Chef mới); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 230. GW-ROUTE-0230 — Catch-all `api-route` (POST /api/users/chefs) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0230 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/chefs) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0230] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin tạo tài khoản Chef mới` (`POST /api/users/chefs`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/chefs` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/chefs` (Admin tạo tài khoản Chef mới); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 231. GW-ROUTE-0231 — Catch-all `api-route` (POST /api/users/chefs) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0231 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/chefs) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0231] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin tạo tài khoản Chef mới` (`POST /api/users/chefs`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/chefs` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/chefs` (Admin tạo tài khoản Chef mới); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 232. GW-ROUTE-0232 — Catch-all `api-route` (POST /api/users/chefs) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0232 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (POST /api/users/chefs) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0232] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin tạo tài khoản Chef mới` (`POST /api/users/chefs`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `POST /api/users/chefs` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `POST /api/users/chefs` (Admin tạo tài khoản Chef mới); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 233. GW-ROUTE-0233 — Catch-all `api-route` (PUT /api/users/2001/role) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0233 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/2001/role) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0233] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin cập nhật vai trò người dùng` (`PUT /api/users/2001/role`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/2001/role` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/2001/role` (Admin cập nhật vai trò người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 234. GW-ROUTE-0234 — Catch-all `api-route` (PUT /api/users/2001/role) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0234 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/2001/role) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0234] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin cập nhật vai trò người dùng` (`PUT /api/users/2001/role`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/2001/role` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/2001/role` (Admin cập nhật vai trò người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 235. GW-ROUTE-0235 — Catch-all `api-route` (PUT /api/users/2001/role) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0235 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/2001/role) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0235] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin cập nhật vai trò người dùng` (`PUT /api/users/2001/role`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/2001/role` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/2001/role` (Admin cập nhật vai trò người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 236. GW-ROUTE-0236 — Catch-all `api-route` (PUT /api/users/2001/role) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0236 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (PUT /api/users/2001/role) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0236] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin cập nhật vai trò người dùng` (`PUT /api/users/2001/role`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `PUT /api/users/2001/role` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `PUT /api/users/2001/role` (Admin cập nhật vai trò người dùng); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 237. GW-ROUTE-0237 — Catch-all `api-route` (GET /api/users/revenue) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0237 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/revenue) — Định tuyến đúng về `backend-cluster` qua catch-all `api-route` [GW-ROUTE-0237] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin/Chef xem báo cáo chia sẻ doanh thu` (`GET /api/users/revenue`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Định tuyến đúng về `backend-cluster` qua catch-all `api-route`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Stub `backend-cluster` trả 200/201 hợp lệ. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/revenue` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/revenue` (Admin/Chef xem báo cáo chia sẻ doanh thu); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Stub `backend-cluster` trả 200/201 hợp lệ. |
| 8 | **Kết quả mong đợi** | Request rơi đúng vào `api-route` (`backend-cluster:5000`), không bị chặn nhầm bởi 7 microservice vệ tinh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 238. GW-ROUTE-0238 — Catch-all `api-route` (GET /api/users/revenue) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0238 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/revenue) — Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều [GW-ROUTE-0238] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin/Chef xem báo cáo chia sẻ doanh thu` (`GET /api/users/revenue`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Chuyển tiếp nguyên vẹn header `Set-Cookie` (HttpOnly, SameSite=Lax, Path=/api/auth) và `Cookie` hai chiều. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/revenue` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/revenue` (Admin/Chef xem báo cáo chia sẻ doanh thu); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Cookie: refreshToken=rt-old`; `backend-cluster` phản hồi `Set-Cookie: refreshToken=rt-new; Path=/api/auth; HttpOnly; SameSite=Lax`. |
| 8 | **Kết quả mong đợi** | Gateway truyền đủ `Cookie` xuống `backend-cluster` và trả nguyên vẹn `Set-Cookie` (giữ đủ cờ `HttpOnly`, `SameSite`, `Path`) về trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 239. GW-ROUTE-0239 — Catch-all `api-route` (GET /api/users/revenue) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0239 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/revenue) — Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend [GW-ROUTE-0239] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin/Chef xem báo cáo chia sẻ doanh thu` (`GET /api/users/revenue`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Truyền đồng bộ cả JWT gốc lẫn bộ 4 header `X-User-*` cho `IdentityPropagationMiddleware` của backend. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/revenue` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/revenue` (Admin/Chef xem báo cáo chia sẻ doanh thu); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: Client gửi `Authorization: Bearer <JWT Admin 9001, email='admin@test', subscriptionActive='true'>`. |
| 8 | **Kết quả mong đợi** | `backend-cluster` nhận được cả `Authorization` lẫn `X-User-Id='9001'`, `X-User-Role='ADMIN'`, `X-User-Email='admin@test'`, `X-Subscription-Active='true'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 240. GW-ROUTE-0240 — Catch-all `api-route` (GET /api/users/revenue) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0240 |
| 3 | **Tên kiểm thử** | Catch-all `api-route` (GET /api/users/revenue) — Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster` [GW-ROUTE-0240] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chuyển tiếp endpoint `Admin/Chef xem báo cáo chia sẻ doanh thu` (`GET /api/users/revenue`) qua catch-all `/api/{**catch-all}` về `backend-cluster`: Bảo toàn mã lỗi phân quyền 401/403/409 từ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Bearer JWT theo kịch bản + Cookie phiên. 3) Gửi `GET /api/users/revenue` qua Gateway kèm dữ liệu/header: JSON payload / Cookie theo endpoint. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Đối chiếu request/response tại `backend-cluster` và xác nhận 0 lượt gọi sang các cluster khác. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Endpoint: `GET /api/users/revenue` (Admin/Chef xem báo cáo chia sẻ doanh thu); Route khớp: `api-route` -> `backend-cluster`; Kịch bản: `backend-cluster` trả 401/403/409 kèm thông điệp lỗi JSON. |
| 8 | **Kết quả mong đợi** | Client nhận chính xác mã HTTP 401/403/409 và payload JSON từ backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (api-route -> backend-cluster); backend/Middlewares/IdentityPropagationMiddleware.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 241. GW-ROUTE-0241 — Cấu hình Production Docker DNS cho `backend-cluster` -> `http://backend:5000` [GW-ROUTE-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0241 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `backend-cluster` -> `http://backend:5000` [GW-ROUTE-0241] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `backend-cluster` phân giải đích đến là `http://backend:5000`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `backend-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://backend:5000'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `backend-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://backend:5000` cho `backend-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:backend-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 242. GW-ROUTE-0242 — Cấu hình Development Localhost cho `backend-cluster` -> `http://localhost:5000` [GW-ROUTE-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0242 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `backend-cluster` -> `http://localhost:5000` [GW-ROUTE-0242] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `backend-cluster` ghi đè đích đến thành `http://localhost:5000` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `backend-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5000'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `backend-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `backend-cluster` được override sạch sang `http://localhost:5000`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:backend-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 243. GW-ROUTE-0243 — Ghi đè địa chỉ `backend-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address` [GW-ROUTE-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0243 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `backend-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address` [GW-ROUTE-0243] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `backend-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address=http://custom-1.internal:9001`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `backend-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-1.internal:9001`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__backend-cluster__Destinations__primary__Address=http://custom-1.internal:9001`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 244. GW-ROUTE-0244 — Cấu hình Production Docker DNS cho `billing-cluster` -> `http://billing-service:5002` [GW-ROUTE-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0244 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `billing-cluster` -> `http://billing-service:5002` [GW-ROUTE-0244] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `billing-cluster` phân giải đích đến là `http://billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `billing-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://billing-service:5002'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `billing-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://billing-service:5002` cho `billing-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:billing-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 245. GW-ROUTE-0245 — Cấu hình Development Localhost cho `billing-cluster` -> `http://localhost:5002` [GW-ROUTE-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0245 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `billing-cluster` -> `http://localhost:5002` [GW-ROUTE-0245] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `billing-cluster` ghi đè đích đến thành `http://localhost:5002` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `billing-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5002'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `billing-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `billing-cluster` được override sạch sang `http://localhost:5002`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:billing-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 246. GW-ROUTE-0246 — Ghi đè địa chỉ `billing-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address` [GW-ROUTE-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0246 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `billing-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address` [GW-ROUTE-0246] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `billing-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address=http://custom-2.internal:9002`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `billing-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-2.internal:9002`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__billing-cluster__Destinations__primary__Address=http://custom-2.internal:9002`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 247. GW-ROUTE-0247 — Cấu hình Production Docker DNS cho `catalog-cluster` -> `http://catalog-service:5003` [GW-ROUTE-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0247 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `catalog-cluster` -> `http://catalog-service:5003` [GW-ROUTE-0247] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `catalog-cluster` phân giải đích đến là `http://catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `catalog-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://catalog-service:5003'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `catalog-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://catalog-service:5003` cho `catalog-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:catalog-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 248. GW-ROUTE-0248 — Cấu hình Development Localhost cho `catalog-cluster` -> `http://localhost:5003` [GW-ROUTE-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0248 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `catalog-cluster` -> `http://localhost:5003` [GW-ROUTE-0248] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `catalog-cluster` ghi đè đích đến thành `http://localhost:5003` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `catalog-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5003'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `catalog-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `catalog-cluster` được override sạch sang `http://localhost:5003`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:catalog-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 249. GW-ROUTE-0249 — Ghi đè địa chỉ `catalog-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address` [GW-ROUTE-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0249 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `catalog-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address` [GW-ROUTE-0249] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `catalog-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address=http://custom-3.internal:9003`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `catalog-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-3.internal:9003`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__catalog-cluster__Destinations__primary__Address=http://custom-3.internal:9003`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 250. GW-ROUTE-0250 — Cấu hình Production Docker DNS cho `contest-cluster` -> `http://contest-service:5004` [GW-ROUTE-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0250 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `contest-cluster` -> `http://contest-service:5004` [GW-ROUTE-0250] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `contest-cluster` phân giải đích đến là `http://contest-service:5004`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `contest-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://contest-service:5004'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `contest-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://contest-service:5004` cho `contest-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:contest-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 251. GW-ROUTE-0251 — Cấu hình Development Localhost cho `contest-cluster` -> `http://localhost:5004` [GW-ROUTE-0251]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 251 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0251 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `contest-cluster` -> `http://localhost:5004` [GW-ROUTE-0251] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `contest-cluster` ghi đè đích đến thành `http://localhost:5004` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `contest-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5004'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `contest-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `contest-cluster` được override sạch sang `http://localhost:5004`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:contest-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 252. GW-ROUTE-0252 — Ghi đè địa chỉ `contest-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address` [GW-ROUTE-0252]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 252 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0252 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `contest-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address` [GW-ROUTE-0252] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `contest-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address=http://custom-4.internal:9004`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `contest-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-4.internal:9004`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__contest-cluster__Destinations__primary__Address=http://custom-4.internal:9004`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 253. GW-ROUTE-0253 — Cấu hình Production Docker DNS cho `payment-cluster` -> `http://payment-service:5005` [GW-ROUTE-0253]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 253 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0253 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `payment-cluster` -> `http://payment-service:5005` [GW-ROUTE-0253] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `payment-cluster` phân giải đích đến là `http://payment-service:5005`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `payment-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://payment-service:5005'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `payment-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://payment-service:5005` cho `payment-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:payment-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 254. GW-ROUTE-0254 — Cấu hình Development Localhost cho `payment-cluster` -> `http://localhost:5005` [GW-ROUTE-0254]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 254 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0254 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `payment-cluster` -> `http://localhost:5005` [GW-ROUTE-0254] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `payment-cluster` ghi đè đích đến thành `http://localhost:5005` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `payment-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5005'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `payment-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `payment-cluster` được override sạch sang `http://localhost:5005`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:payment-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 255. GW-ROUTE-0255 — Ghi đè địa chỉ `payment-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address` [GW-ROUTE-0255]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 255 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0255 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `payment-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address` [GW-ROUTE-0255] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `payment-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address=http://custom-5.internal:9005`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `payment-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-5.internal:9005`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__payment-cluster__Destinations__primary__Address=http://custom-5.internal:9005`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 256. GW-ROUTE-0256 — Cấu hình Production Docker DNS cho `media-cluster` -> `http://media-service:5006` [GW-ROUTE-0256]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 256 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0256 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `media-cluster` -> `http://media-service:5006` [GW-ROUTE-0256] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `media-cluster` phân giải đích đến là `http://media-service:5006`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `media-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://media-service:5006'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `media-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://media-service:5006` cho `media-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:media-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 257. GW-ROUTE-0257 — Cấu hình Development Localhost cho `media-cluster` -> `http://localhost:5006` [GW-ROUTE-0257]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 257 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0257 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `media-cluster` -> `http://localhost:5006` [GW-ROUTE-0257] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `media-cluster` ghi đè đích đến thành `http://localhost:5006` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `media-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5006'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `media-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `media-cluster` được override sạch sang `http://localhost:5006`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:media-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 258. GW-ROUTE-0258 — Ghi đè địa chỉ `media-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__media-cluster__Destinations__primary__Address` [GW-ROUTE-0258]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 258 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0258 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `media-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__media-cluster__Destinations__primary__Address` [GW-ROUTE-0258] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `media-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__media-cluster__Destinations__primary__Address=http://custom-6.internal:9006`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `media-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-6.internal:9006`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__media-cluster__Destinations__primary__Address=http://custom-6.internal:9006`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 259. GW-ROUTE-0259 — Cấu hình Production Docker DNS cho `notification-cluster` -> `http://notification-service:5007` [GW-ROUTE-0259]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 259 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0259 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `notification-cluster` -> `http://notification-service:5007` [GW-ROUTE-0259] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `notification-cluster` phân giải đích đến là `http://notification-service:5007`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `notification-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://notification-service:5007'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `notification-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://notification-service:5007` cho `notification-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:notification-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 260. GW-ROUTE-0260 — Cấu hình Development Localhost cho `notification-cluster` -> `http://localhost:5007` [GW-ROUTE-0260]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 260 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0260 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `notification-cluster` -> `http://localhost:5007` [GW-ROUTE-0260] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `notification-cluster` ghi đè đích đến thành `http://localhost:5007` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `notification-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5007'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `notification-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `notification-cluster` được override sạch sang `http://localhost:5007`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:notification-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 261. GW-ROUTE-0261 — Ghi đè địa chỉ `notification-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address` [GW-ROUTE-0261]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 261 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0261 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `notification-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address` [GW-ROUTE-0261] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address=http://custom-7.internal:9007`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `notification-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-7.internal:9007`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__notification-cluster__Destinations__primary__Address=http://custom-7.internal:9007`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 262. GW-ROUTE-0262 — Cấu hình Production Docker DNS cho `community-cluster` -> `http://community-service:5008` [GW-ROUTE-0262]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 262 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0262 |
| 3 | **Tên kiểm thử** | Cấu hình Production Docker DNS cho `community-cluster` -> `http://community-service:5008` [GW-ROUTE-0262] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Production` (`gateway/appsettings.json`), `community-cluster` phân giải đích đến là `http://community-service:5008`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` với `ASPNETCORE_ENVIRONMENT=Production`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `community-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://community-service:5008'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Production`; ClusterId: `community-cluster`. |
| 8 | **Kết quả mong đợi** | Cấu hình YARP nạp chính xác địa chỉ nội bộ Docker `http://community-service:5008` cho `community-cluster`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.json (Clusters:community-cluster); docker-compose.yml. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 263. GW-ROUTE-0263 — Cấu hình Development Localhost cho `community-cluster` -> `http://localhost:5008` [GW-ROUTE-0263]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 263 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0263 |
| 3 | **Tên kiểm thử** | Cấu hình Development Localhost cho `community-cluster` -> `http://localhost:5008` [GW-ROUTE-0263] |
| 4 | **Mô tả kiểm thử** | Xác minh trong môi trường `Development` (`gateway/appsettings.Development.json`), `community-cluster` ghi đè đích đến thành `http://localhost:5008` để chạy debug cục bộ ngoài Docker. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Nạp `appsettings.json` + `appsettings.Development.json` với `ASPNETCORE_ENVIRONMENT=Development`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Đọc cấu hình `IProxyConfigProvider` cho `community-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra `Destinations['primary'].Address == 'http://localhost:5008'`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Environment: `Development`; ClusterId: `community-cluster`. |
| 8 | **Kết quả mong đợi** | Địa chỉ đích của `community-cluster` được override sạch sang `http://localhost:5008`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/appsettings.Development.json (Clusters:community-cluster). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 264. GW-ROUTE-0264 — Ghi đè địa chỉ `community-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__community-cluster__Destinations__primary__Address` [GW-ROUTE-0264]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 264 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0264 |
| 3 | **Tên kiểm thử** | Ghi đè địa chỉ `community-cluster` qua biến môi trường chuẩn Docker Compose `ReverseProxy__Clusters__community-cluster__Destinations__primary__Address` [GW-ROUTE-0264] |
| 4 | **Mô tả kiểm thử** | Xác minh biến môi trường trong `docker-compose.yml` có độ ưu tiên cao nhất khi cấu hình địa chỉ `community-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Đặt env `ReverseProxy__Clusters__community-cluster__Destinations__primary__Address=http://custom-8.internal:9008`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Không cần token. 3) Gửi `GET /health` qua Gateway kèm dữ liệu/header: Kiểm tra `IProxyConfigProvider` của `community-cluster`. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Xác nhận địa chỉ đích nhận giá trị `http://custom-8.internal:9008`. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Env var: `ReverseProxy__Clusters__community-cluster__Destinations__primary__Address=http://custom-8.internal:9008`. |
| 8 | **Kết quả mong đợi** | Biến môi trường ghi đè thành công giá trị tĩnh trong `appsettings.json`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: docker-compose.yml (gateway.environment); Program.cs (LoadFromConfig). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 265. GW-ROUTE-0265 — Giao thức HTTP & An toàn chuyển tiếp — Đính kèm tự động bộ header `X-Forwarded-For`, `X-Forwarded-Proto`, `X-Forwarded-Host` xuống microservice [GW-ROUTE-0265]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 265 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0265 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Đính kèm tự động bộ header `X-Forwarded-For`, `X-Forwarded-Proto`, `X-Forwarded-Host` xuống microservice [GW-ROUTE-0265] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Đính kèm tự động bộ header `X-Forwarded-For`, `X-Forwarded-Proto`, `X-Forwarded-Host` xuống microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client IP `192.168.10.55`, Host `api.jamesthew.test`, HTTP. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/recipes`; Thiết lập: Client IP `192.168.10.55`, Host `api.jamesthew.test`, HTTP. |
| 8 | **Kết quả mong đợi** | Upstream `catalog-cluster` nhận đúng `X-Forwarded-For`, `X-Forwarded-Proto='http'`, `X-Forwarded-Host='api.jamesthew.test'` theo mặc định YARP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 266. GW-ROUTE-0266 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phản hồi rỗng HTTP 204 No Content không tự chèn body thừa [GW-ROUTE-0266]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 266 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0266 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phản hồi rỗng HTTP 204 No Content không tự chèn body thừa [GW-ROUTE-0266] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn phản hồi rỗng HTTP 204 No Content không tự chèn body thừa. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả `204 No Content` không có body. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `DELETE /api/contests/3001` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `DELETE /api/contests/3001`; Thiết lập: Upstream trả `204 No Content` không có body. |
| 8 | **Kết quả mong đợi** | Gateway trả đúng `204 No Content` với độ dài nội dung bằng 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 267. GW-ROUTE-0267 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header điều kiện cache `ETag` và `If-None-Match` -> HTTP 304 Not Modified [GW-ROUTE-0267]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 267 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0267 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header điều kiện cache `ETag` và `If-None-Match` -> HTTP 304 Not Modified [GW-ROUTE-0267] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn header điều kiện cache `ETag` và `If-None-Match` -> HTTP 304 Not Modified. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client gửi `If-None-Match: "v1-etag"`; `catalog-cluster` trả `304 Not Modified`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/categories` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/categories`; Thiết lập: Client gửi `If-None-Match: "v1-etag"`; `catalog-cluster` trả `304 Not Modified`. |
| 8 | **Kết quả mong đợi** | Gateway chuyển tiếp `If-None-Match` xuống upstream và trả nguyên trạng `304 Not Modified` kèm `ETag`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 268. GW-ROUTE-0268 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header `Location` khi upstream trả HTTP 201 Created sau khi tạo tài nguyên [GW-ROUTE-0268]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 268 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0268 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn header `Location` khi upstream trả HTTP 201 Created sau khi tạo tài nguyên [GW-ROUTE-0268] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn header `Location` khi upstream trả HTTP 201 Created sau khi tạo tài nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: `contest-cluster` trả `201 Created` kèm `Location: /api/contests/3099`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/contests` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `POST /api/contests`; Thiết lập: `contest-cluster` trả `201 Created` kèm `Location: /api/contests/3099`. |
| 8 | **Kết quả mong đợi** | Client nhận đúng `201 Created`, header `Location: /api/contests/3099` và JSON body. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 269. GW-ROUTE-0269 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: gzip` khi client gửi `Accept-Encoding: gzip` [GW-ROUTE-0269]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 269 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0269 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: gzip` khi client gửi `Accept-Encoding: gzip` [GW-ROUTE-0269] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn nén nội dung `Content-Encoding: gzip` khi client gửi `Accept-Encoding: gzip`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream nén phản hồi JSON lớn bằng `gzip`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/recipes`; Thiết lập: Upstream nén phản hồi JSON lớn bằng `gzip`. |
| 8 | **Kết quả mong đợi** | Gateway truyền thẳng luồng byte `gzip` không làm hỏng checksum giải nén ở trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 270. GW-ROUTE-0270 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: br` (Brotli) [GW-ROUTE-0270]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 270 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0270 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn nén nội dung `Content-Encoding: br` (Brotli) [GW-ROUTE-0270] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn nén nội dung `Content-Encoding: br` (Brotli). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả payload nén `br`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/tips` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/tips`; Thiết lập: Upstream trả payload nén `br`. |
| 8 | **Kết quả mong đợi** | Client giải nén Brotli nhận JSON hợp lệ 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 271. GW-ROUTE-0271 — Giao thức HTTP & An toàn chuyển tiếp — Truyền tải Chunked Transfer-Encoding cho phản hồi danh sách lớn mà không bị cắt giữa chừng [GW-ROUTE-0271]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 271 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0271 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Truyền tải Chunked Transfer-Encoding cho phản hồi danh sách lớn mà không bị cắt giữa chừng [GW-ROUTE-0271] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Truyền tải Chunked Transfer-Encoding cho phản hồi danh sách lớn mà không bị cắt giữa chừng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream stream JSON 2MB qua `Transfer-Encoding: chunked`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/recipes` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/recipes`; Thiết lập: Upstream stream JSON 2MB qua `Transfer-Encoding: chunked`. |
| 8 | **Kết quả mong đợi** | Client đọc trọn vẹn toàn bộ JSON 2MB hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 272. GW-ROUTE-0272 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `HEAD` trên các tài nguyên đọc danh mục [GW-ROUTE-0272]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 272 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0272 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `HEAD` trên các tài nguyên đọc danh mục [GW-ROUTE-0272] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn phương thức `HEAD` trên các tài nguyên đọc danh mục. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi `HEAD /api/recipes`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `HEAD /api/recipes` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `HEAD /api/recipes`; Thiết lập: Gửi `HEAD /api/recipes`. |
| 8 | **Kết quả mong đợi** | Upstream nhận đúng verb `HEAD`; phản hồi giữ nguyên headers và không gửi phần thân. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 273. GW-ROUTE-0273 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `PATCH` kèm JSON body một phần xuống `notification-cluster` [GW-ROUTE-0273]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 273 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0273 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn phương thức `PATCH` kèm JSON body một phần xuống `notification-cluster` [GW-ROUTE-0273] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn phương thức `PATCH` kèm JSON body một phần xuống `notification-cluster`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gửi `PATCH /api/notifications/admin/schedules/1/toggle`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `PATCH /api/notifications/admin/schedules/1/toggle` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `PATCH /api/notifications/admin/schedules/1/toggle`; Thiết lập: Gửi `PATCH /api/notifications/admin/schedules/1/toggle`. |
| 8 | **Kết quả mong đợi** | `notification-cluster` nhận đúng verb `PATCH` và trả kết quả toggle 200 OK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 274. GW-ROUTE-0274 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn UTF-8 tiếng Việt có dấu và ký tự đặc biệt trong JSON request body kích thước 256 KB [GW-ROUTE-0274]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 274 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0274 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn UTF-8 tiếng Việt có dấu và ký tự đặc biệt trong JSON request body kích thước 256 KB [GW-ROUTE-0274] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn UTF-8 tiếng Việt có dấu và ký tự đặc biệt trong JSON request body kích thước 256 KB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: POST bài dự thi công thức tiếng Việt 256 KB. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/contests/3001/entries` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `POST /api/contests/3001/entries`; Thiết lập: POST bài dự thi công thức tiếng Việt 256 KB. |
| 8 | **Kết quả mong đợi** | `contest-cluster` đọc lại chuỗi UTF-8 khớp từng ký tự với bản gốc client gửi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 275. GW-ROUTE-0275 — Giao thức HTTP & An toàn chuyển tiếp — Không tự bịa/tiêm header nội bộ `X-Service-Key` khi người dùng bên ngoài gọi `/api/payments/charge` qua Gateway [GW-ROUTE-0275]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 275 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0275 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Không tự bịa/tiêm header nội bộ `X-Service-Key` khi người dùng bên ngoài gọi `/api/payments/charge` qua Gateway [GW-ROUTE-0275] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Không tự bịa/tiêm header nội bộ `X-Service-Key` khi người dùng bên ngoài gọi `/api/payments/charge` qua Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Browser/client ngoài gọi `POST /api/payments/charge` không có `X-Service-Key`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/payments/charge` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `POST /api/payments/charge`; Thiết lập: Browser/client ngoài gọi `POST /api/payments/charge` không có `X-Service-Key`. |
| 8 | **Kết quả mong đợi** | Gateway KHÔNG gắn `X-Service-Key` nội bộ; `payment-cluster` từ chối truy cập trái phép đúng thiết kế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 276. GW-ROUTE-0276 — Giao thức HTTP & An toàn chuyển tiếp — Không tự tiêm `X-Service-Key` khi người dùng ngoài gọi endpoint nội bộ trên `/api/subscriptions` [GW-ROUTE-0276]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 276 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0276 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Không tự tiêm `X-Service-Key` khi người dùng ngoài gọi endpoint nội bộ trên `/api/subscriptions` [GW-ROUTE-0276] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Không tự tiêm `X-Service-Key` khi người dùng ngoài gọi endpoint nội bộ trên `/api/subscriptions`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Client ngoài gọi `POST /api/subscriptions/internal-sync` không có service key. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/subscriptions/internal-sync` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `POST /api/subscriptions/internal-sync`; Thiết lập: Client ngoài gọi `POST /api/subscriptions/internal-sync` không có service key. |
| 8 | **Kết quả mong đợi** | Gateway không leo thang đặc quyền liên dịch vụ; `billing-cluster` từ chối hợp lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 277. GW-ROUTE-0277 — Giao thức HTTP & An toàn chuyển tiếp — Chuyển tiếp `X-Service-Key` hợp lệ nếu caller nội bộ được phép đi qua Gateway trong môi trường kiểm thử tích hợp [GW-ROUTE-0277]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 277 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0277 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Chuyển tiếp `X-Service-Key` hợp lệ nếu caller nội bộ được phép đi qua Gateway trong môi trường kiểm thử tích hợp [GW-ROUTE-0277] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Chuyển tiếp `X-Service-Key` hợp lệ nếu caller nội bộ được phép đi qua Gateway trong môi trường kiểm thử tích hợp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Test harness gửi `X-Service-Key: <qa-test-key>`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/payments` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/payments`; Thiết lập: Test harness gửi `X-Service-Key: <qa-test-key>`. |
| 8 | **Kết quả mong đợi** | Header `X-Service-Key` đến được `payment-cluster` không bị YARP lọc mất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 278. GW-ROUTE-0278 — Giao thức HTTP & An toàn chuyển tiếp — Phân biệt rõ lỗi `404` từ `backend-cluster` (`/api/does-not-exist`) với `404` trực tiếp từ Gateway (`/outside-api-does-not-exist`) [GW-ROUTE-0278]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 278 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0278 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Phân biệt rõ lỗi `404` từ `backend-cluster` (`/api/does-not-exist`) với `404` trực tiếp từ Gateway (`/outside-api-does-not-exist`) [GW-ROUTE-0278] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Phân biệt rõ lỗi `404` từ `backend-cluster` (`/api/does-not-exist`) với `404` trực tiếp từ Gateway (`/outside-api-does-not-exist`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Gọi `/api/does-not-exist` rồi gọi `/outside-api-does-not-exist`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /outside-api-does-not-exist` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /outside-api-does-not-exist`; Thiết lập: Gọi `/api/does-not-exist` rồi gọi `/outside-api-does-not-exist`. |
| 8 | **Kết quả mong đợi** | `/api/does-not-exist` được forward tới `backend-cluster`; còn `/outside-api-does-not-exist` không khớp route YARP nào nên Gateway trả 404 ngay tại biên mà 0 cluster nào bị gọi! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 279. GW-ROUTE-0279 — Giao thức HTTP & An toàn chuyển tiếp — Tự động nạp lại bảng định tuyến (Hot Reload) khi `IConfiguration` của `ReverseProxy` thay đổi lúc runtime [GW-ROUTE-0279]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 279 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0279 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Tự động nạp lại bảng định tuyến (Hot Reload) khi `IConfiguration` của `ReverseProxy` thay đổi lúc runtime [GW-ROUTE-0279] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Tự động nạp lại bảng định tuyến (Hot Reload) khi `IConfiguration` của `ReverseProxy` thay đổi lúc runtime. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Cập nhật địa chỉ destination trong file cấu hình có `reloadOnChange: true`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `GET /api/faqs` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `GET /api/faqs`; Thiết lập: Cập nhật địa chỉ destination trong file cấu hình có `reloadOnChange: true`. |
| 8 | **Kết quả mong đợi** | `LoadFromConfig` của YARP nhận cấu hình mới mà không làm rớt các request đang xử lý. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 280. GW-ROUTE-0280 — Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn mã trạng thái `429 Too Many Requests` và header `Retry-After` nếu upstream bật giới hạn tốc độ [GW-ROUTE-0280]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 280 |
| 2 | **ID/Mã kiểm thử** | GW-ROUTE-0280 |
| 3 | **Tên kiểm thử** | Giao thức HTTP & An toàn chuyển tiếp — Bảo toàn mã trạng thái `429 Too Many Requests` và header `Retry-After` nếu upstream bật giới hạn tốc độ [GW-ROUTE-0280] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ trung thực của tầng HTTP Reverse Proxy trên YARP Gateway: Bảo toàn mã trạng thái `429 Too Many Requests` và header `Retry-After` nếu upstream bật giới hạn tốc độ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho JamesThew.Gateway (.NET 10 + YARP ReverseProxy 2.3.0) chạy ở cổng 8000; 8 upstream clusters (`backend:5000`, `billing-service:5002`, `catalog-service:5003`, `contest-service:5004`, `payment-service:5005`, `media-service:5006`, `notification-service:5007`, `community-service:5008`) được gắn WireMock/TestServer stub ghi nhận chính xác request path, query, method, body và headers chuyển tiếp; cấu hình `Jwt:Key` >= 32 byte riêng cho QA (`ClockSkew=0`), `Cors:AllowedOrigins` gồm localhost QA; không nối production. |
| 6 | **Các bước thực hiện** | 1) Khởi động Gateway cùng 8 upstream HTTP stubs; thiết lập trạng thái upstream: Upstream trả `429` kèm `Retry-After: 30`. 2) Chuẩn bị request client gửi tới Gateway (`http://localhost:8000`) với ngữ cảnh xác thực: Theo kịch bản. 3) Gửi `POST /api/contests/entries/4001/vote` qua Gateway kèm dữ liệu/header: Theo kịch bản. 4) Thu thập HTTP status, response headers và payload mà Gateway trả về cho client. 5) Kiểm tra bản ghi spy trên cả 8 upstream clusters: Kiểm tra headers, status code và số lệnh gọi trên các upstream. 6) Lưu trace request/response đã che (mask) chuỗi JWT, cookie phiên và `X-Service-Key`. |
| 7 | **Dữ liệu để kiểm thử** | Request: `POST /api/contests/entries/4001/vote`; Thiết lập: Upstream trả `429` kèm `Retry-After: 30`. |
| 8 | **Kết quả mong đợi** | Client nhận nguyên trạng `429 Too Many Requests` và `Retry-After: 30`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: gateway/Program.cs; gateway/appsettings.json; YARP HttpForwarder. Thiết kế test case chi tiết; chưa chạy thực tế. |
