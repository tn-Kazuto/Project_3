# 09-gateway — Bộ Test Case Chi Tiết API Gateway (YARP Reverse Proxy)

Tài liệu này là bộ sổ kiểm thử chi tiết dành riêng cho **API Gateway** (`gateway/`), được thiết kế trực tiếp từ mã nguồn `.NET 10 + YARP 2.3.0` của dự án James Thew Culinary Atelier với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `09-gateway`

- [09-gateway.xlsx](09-gateway.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **4 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [09-gateway.csv](09-gateway.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **1.240 test case** nối tiếp (`STT` 1..1240) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc chạy tự động.
- **4 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Phạm vi chức năng & thành phần kỹ thuật | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `GW-ROUTE` | [GW-ROUTE.md](GW-ROUTE.md) | Chuyển tiếp định tuyến YARP tới 8 Upstream Clusters & Bảo toàn HTTP Contract | **280** | 67 | 171 | 42 |
| 2 | `GW-MATCH` | [GW-MATCH.md](GW-MATCH.md) | Thứ tự ưu tiên Route (Order -2/-1/0), Phân tách /api/recipes, Versioning /api/v1 & Encoding | **380** | 84 | 154 | 142 |
| 3 | `GW-CORS` | [GW-CORS.md](GW-CORS.md) | Chính sách CORS, Giải mã JWT & Truyền Header Định danh (GatewayTokenPropagationMiddleware) | **360** | 121 | 119 | 120 |
| 4 | `GW-INFRA` | [GW-INFRA.md](GW-INFRA.md) | SignalR WebSockets, Swagger OpenAPI, /health Liveness, Cô lập lỗi Bulkhead & Container Security | **220** | 59 | 61 | 100 |
| | **TỔNG** | | **Toàn bộ Service 09 - API Gateway (YARP)** | **1240** | **331** | **505** | **404** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 4 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các điểm lưu ý & phát hiện Bảo mật / Định tuyến từ Senior QA khi đối chiếu mã nguồn

1. **Phát hiện kiểm toán Header Spoofing trên `X-User-Id` và `X-User-Email` (`GatewayTokenPropagationMiddleware.cs` dòng 69–78):** Gateway luôn ghi đè `X-User-Role` (về `GUEST` nếu không có/sai JWT) và `X-Subscription-Active` (về `false`), nhờ đó `backend/Middlewares/IdentityPropagationMiddleware.cs` không bị leo thang quyền ẩn danh. Tuy nhiên `X-User-Id` và `X-User-Email` hiện chỉ được gán bên trong `if (!string.IsNullOrEmpty(...))` mà chưa gọi `Headers.Remove(...)` trước đó. Nhóm `GW-CORS` có bộ case kiểm toán riêng cho điểm này để team dev bổ sung xóa sạch 4 header `X-User-*` từ client đầu hàm `InvokeAsync`.
2. **Cơ chế Non-Short-Circuit khi JWT hết hạn tại Gateway:** Khi trình duyệt gửi kèm Bearer JWT đã hết hạn (`ClockSkew = TimeSpan.Zero`), Gateway bắt ngoại lệ, log warning, ép `X-User-Role = GUEST`, `X-Subscription-Active = false` nhưng **vẫn chuyển tiếp request** xuống microservice (giữ nguyên header `Authorization`). Nhờ vậy các API `[AllowAnonymous]` (như đọc công thức miễn phí `/api/recipes` hay `/api/notifications/push-config`) vẫn trả `200`, còn API `[Authorize]` sẽ do chính microservice đích trả `401`.
3. **Tương tác giữa `?access_token=` của SignalR và Gateway:** Trên kết nối WebSocket `/hub/notifications?access_token=<jwt>`, trình duyệt không gửi header `Authorization: Bearer`. Gateway gán `X-User-Role: GUEST` nhưng bảo toàn nguyên vẹn query `?access_token=` qua YARP tới `notification-cluster` để `JwtBearerEvents.OnMessageReceived` của NotificationService tự xác thực.
4. **Sự phân tách tinh vi dưới không gian `/api/recipes/*` giữa `catalog-cluster` và `community-cluster`:** `/api/recipes` và `/api/recipes/501` đi về `catalog-cluster`, nhưng `/api/recipes/share-counts` (`Order: -2`), `/api/recipes/{recipeId:int}/comments` (`Order: -2`), `/comments/{**catch-all}` (`Order: -1`), `/share` (`Order: -1`) và `/shares` (`Order: -1`) được tách sang `community-cluster`. Nếu `{recipeId}` không phải số nguyên Int32 (ví dụ `abc` hoặc tràn `2147483648`), ràng buộc `:int` trượt và request rơi ngược về `recipes-route` của `catalog-cluster`!
5. **Độ ưu tiên `Order: 0` mặc định trên các catch-all của `catalog-cluster`:** Khác với `notifications-route`/`contests-route` có `"Order": -1`, các route `recipes-route`, `tips-route`, `categories-route`, `faqs-route` không khai báo `Order` (mặc định `0` ngang với `api-route` `/api/{**catch-all}`). Chúng vẫn thắng `api-route` nhờ bộ định tuyến ASP.NET Core ưu tiên mẫu có nhiều segment cố định (literal segments) hơn.
6. **Khoảng trống route `/api/v1/*` cho một số service:** `appsettings.json` đã cấu hình `/api/v1` cho `recipes`, `tips`, `categories`, `faqs`, `feedbacks` và `recipes/{id}/comments`, nhưng **chưa** cấu hình `/api/v1/recipes/{id}/share`, `/api/v1/notifications`, `/api/v1/contests`, `/api/v1/media`. Các đường dẫn này nếu gọi sẽ rơi vào `catalog-cluster` hoặc `backend-cluster` (`404`).
7. **Hành vi gộp mảng `Cors:AllowedOrigins` của `.NET IConfiguration`:** `appsettings.json` có 3 phần tử (`3000`, `5173`, `13000`). Khi `docker-compose.yml` ghi đè `Cors__AllowedOrigins__0=${FRONTEND_ORIGIN}` (hoặc `appsettings.Development.json` khai báo 2 phần tử), `.NET Configuration` gộp theo chỉ số mảng nên index `1` và `2` (`localhost:5173`, `localhost:13000`) từ file gốc vẫn còn trong mảng trừ khi được xóa tường minh.
8. **Thứ tự Middleware Pipeline của `GET /health`:** `app.UseCors` -> `app.MapHealthChecks("/health")` -> `GatewayTokenPropagationMiddleware` -> `app.MapReverseProxy()`. Do đó `/health` có hỗ trợ CORS, không tốn CPU giải mã JWT, và luôn trả `200 Healthy` (Liveness của chính Gateway) ngay cả khi một số upstream cluster phía sau đang bảo trì.

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-gateway-case-register.py
```
