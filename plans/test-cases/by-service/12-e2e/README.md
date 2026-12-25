# 12-e2e — Bộ Test Case Hành Trình End-to-End Xuyên Suốt Gateway & Microservices

Tài liệu này là bộ sổ kiểm thử tích hợp đầu-cuối (**End-to-End**) cho toàn bộ nền tảng **James Thew Culinary Atelier** (`React SPA :3000` -> `YARP API Gateway :8000` -> `8 .NET 10 Microservices` + `SQL Server 2022` + `Redis 7` + `RabbitMQ 3.13`), được thiết kế trực tiếp từ mã nguồn thực tế với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `12-e2e`

- [12-e2e.xlsx](12-e2e.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **10 sheet hành trình** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [12-e2e.csv](12-e2e.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **1,000 test case** nối tiếp (`STT` 1..1000) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ runner Playwright E2E.
- **10 tài liệu Markdown đặc tả chi tiết theo từng hành trình nghiệp vụ liên service:**

| # | Mã hành trình | File chi tiết | Chuỗi hành trình nghiệp vụ & hạ tầng | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `E2E-AUTH` | [E2E-AUTH.md](E2E-AUTH.md) | Hành trình đăng ký gói Monthly/Yearly, Billing/Payment Checkout Saga & đồng bộ Outbox `subscription.activated` | **100** | 80 | 20 | 0 |
| 2 | `E2E-SESSION` | [E2E-SESSION.md](E2E-SESSION.md) | Hành trình phiên đăng nhập, HttpOnly Refresh Token Rotation/Reuse, Single-Flight `401` & phân quyền xuyên Gateway | **100** | 80 | 20 | 0 |
| 3 | `E2E-ENTITLE` | [E2E-ENTITLE.md](E2E-ENTITLE.md) | Hành trình quyền xem nội dung Free/Paid 3 tầng (Redis -> SQL Projection -> Billing HTTP Fallback) & cắt xem trước 30% | **100** | 80 | 20 | 0 |
| 4 | `E2E-RECIPE` | [E2E-RECIPE.md](E2E-RECIPE.md) | Hành trình xuất bản Recipe kèm Upload Media 3 bước (Cloudinary Signed Ticket), xóa Cache Redis & thông báo VIP | **100** | 70 | 25 | 5 |
| 5 | `E2E-TIP` | [E2E-TIP.md](E2E-TIP.md) | Hành trình CRUD Mẹo nấu ăn (`/tips`), kiểm soát quyền sở hữu & ranh giới vai trò `TipCreators` (loại trừ `CHEF`) | **100** | 55 | 40 | 5 |
| 6 | `E2E-ENTRY` | [E2E-ENTRY.md](E2E-ENTRY.md) | Hành trình nộp bài dự thi (Guest & Member), bình chọn chống trùng `RedisVoteGuard` & cập nhật bảng xếp hạng SignalR Live | **100** | 65 | 30 | 5 |
| 7 | `E2E-WINNER` | [E2E-WINNER.md](E2E-WINNER.md) | Hành trình công bố người thắng cuộc (`SelectWinner`), đóng cuộc thi nguyên tử & Fanout đa kênh (`contest.announced`) | **100** | 70 | 25 | 5 |
| 8 | `E2E-COMMUNITY` | [E2E-COMMUNITY.md](E2E-COMMUNITY.md) | Hành trình Feedback, Comment, Rating & Share xuyên `community-service` <-> `catalog-service` <-> `notification-service` | **100** | 50 | 45 | 5 |
| 9 | `E2E-PUSH` | [E2E-PUSH.md](E2E-PUSH.md) | Hành trình đăng ký Device Token, Admin Broadcast, Lịch gửi định kỳ & khử trùng thông báo 3 kênh (SignalR + FCM + REST) | **100** | 70 | 30 | 0 |
| 10 | `E2E-IMPORT` | [E2E-IMPORT.md](E2E-IMPORT.md) | Hành trình khởi động Stack 12 Container (`docker-compose`), Seed dữ liệu & Di trú Legacy Domain lũy đẳng (`sp_getapplock`) | **100** | 70 | 25 | 5 |
| | **TỔNG** | | **Toàn bộ Service 12 - Hành trình End-to-End** | **1000** | **690** | **280** | **30** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 10 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các phát hiện Kiểm toán Tích hợp Liên Service (Cross-Service Audit) từ Senior QA

1. **Hai nhánh bù trừ Saga trong `AuthService.RegisterWithBillingAsync` (`backend/Services/AuthService.cs` dòng 98–120):** `backend` lưu `User` trước khi gọi sang `billing-service:5002`. Nếu Billing trả lỗi 4xx (`IsClientError == true`, ví dụ thẻ bị từ chối 402), `AuthService` tự động `userRepo.Remove(user)` để tránh tài khoản mồ côi; nhưng nếu Billing gặp lỗi 5xx hoặc timeout mạng (`!IsClientError`), `AuthService` cố ý **giữ lại tài khoản ở trạng thái chưa có hạn gói** và hướng dẫn người dùng đăng nhập vào `/profile` để thanh toán lại (`E2E-AUTH-0021`..`0030`).
2. **Khoảng trống thu hồi Refresh Cookie giữa `AuthContext.logout()` và `AuthController.RevokeToken` (`E2E-SESSION-0041`..`0045`):** Backend cung cấp endpoint `POST /api/auth/revoke-token` để thu hồi token trong SQL và xóa cookie `refreshToken` (`Path = "/api/auth"`), trong khi `api.js` dòng 68 kiểm tra chuỗi `/auth/logout` và `AuthContext.logout()` hiện chỉ xóa `localStorage.jamesthew_token` + gỡ FCM token mà chưa gọi endpoint thu hồi cookie trên server.
3. **Kiến trúc kiểm tra quyền 3 tầng Fail-Closed & Kẹp TTL sát giây hết hạn (`CatalogEntitlementService.cs` dòng 17–58):** `catalog-service` kiểm tra quyền xem bài Paid theo thứ tự: `ADMIN/CHEF` (Tier 0) -> Redis `catalog:entitlement:{userId}` (Tier 1, TTL kẹp `Math.Clamp(remainingSeconds, 1, 60)`) -> bảng cục bộ `UserEntitlements` từ RabbitMQ (Tier 2) -> gọi HTTP trực tiếp sang `billing-service:5002` (Tier 3). Khi `billing-service` mất kết nối và projection cục bộ đã hết hạn, hệ thống trả `Inactive` (fail-closed) đảm bảo không bao giờ lộ nội dung trả phí (`E2E-ENTITLE-0036`..`0065`).
4. **Kiến trúc Upload Media Kép qua Gateway (`E2E-RECIPE-0006`..`0010`):** `AdminRecipeModal` và `RecipeVideoField` sử dụng luồng 3 bước chuẩn microservice qua `media-service:5006` (`/api/media/upload-ticket` -> Cloudinary -> `/complete`), nhưng upload ảnh bìa trên `MyRecipesPage.jsx` (dòng 66) vẫn gọi `POST /api/upload` đi qua route catch-all về `backend:5000`. Bộ test kiểm chứng song song cả hai đường dẫn này.
5. **Xung đột quyền `CHEF` giữa giao diện `/chef` và `AppConstants.RoleGroups.TipCreators` (`E2E-TIP-0011`..`0015`):** Route `/chef` trên React render `MyRecipesPage` có hiển thị tab `Tips` và nút tạo mẹo mới cho `CHEF`, nhưng `catalog-service` áp dụng `[Authorize(Roles = AppConstants.RoleGroups.TipCreators)]` (`"ADMIN,MEMBER"`, cố ý loại trừ `CHEF` theo SRS) nên trả về `403 Forbidden`.
6. **Độ ưu tiên định tuyến YARP (`Order: -2 / -1`) cho Community & SignalR Hubs (`gateway/appsettings.json`):** Các nhánh con `/api/recipes/{recipeId:int}/comments`, `/share`, `/shares`, `/api/recipes/share-counts` được gán `Order: -1/-2` để rẽ chính xác sang `community-cluster:5008` trước khi rơi vào `/api/recipes/{**catch-all}` của `catalog-cluster:5003`; tương tự `/hub/notifications` và `/hub/contests` ghi đè `/hub/{**catch-all}` để vào `notification-cluster:5007` (`E2E-COMMUNITY-0001`..`0005`, `E2E-ENTRY-0051`..`0055`, `E2E-PUSH-0056`..`0060`).
7. **Khóa phân tán SQL `sys.sp_getapplock` + `MigrationMarkers` khi khởi động Stack (`CatalogLegacyImporter.cs` dòng 55–110):** Các bộ di trú dữ liệu legacy sử dụng khóa giao dịch độc quyền trên SQL Server kết hợp `SET IDENTITY_INSERT ON` và bảng đánh dấu phiên bản, đảm bảo khởi động song song nhiều container hoặc `docker compose restart` hoàn toàn lũy đẳng và không ghi đè dữ liệu mới (`E2E-IMPORT-0026`..`0055`).

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-e2e-case-register.py
```
