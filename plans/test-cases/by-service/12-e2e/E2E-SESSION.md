# E2E-SESSION — Hành trình phiên đăng nhập, HttpOnly Refresh Token Rotation/Reuse, Single-Flight `401` & phân quyền xuyên Gateway

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `LoginPage`, `AuthContext`, `ProtectedRoute`, `api.js` (`refreshTokenPromise`) -> YARP `GatewayTokenPropagationMiddleware` -> `AuthController` (`login`, `me`, `refresh-token`, `revoke-token`) & toàn bộ 8 downstream clusters
- **Mã nguồn đối chiếu:** `frontend/src/context/AuthContext.jsx`, `frontend/src/services/api.js`, `gateway/Program.cs`, `backend/Controllers/AuthController.cs`
- **Fixture & Topo kiểm thử:** Cookie `refreshToken` (`HttpOnly`, `Path=/api/auth`, 7d), phát hiện tái sử dụng token cũ đã rotate, 5 request 401 đa service song song, chống giả mạo header `X-User-Role`, kiểm toán `logout()` vs `revoke-token`.
- **Tổng số test case:** **100** (`Critical`: 80 · `Major`: 20 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-SESSION-0001` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0001] | Critical | Untested |
| 2 | `E2E-SESSION-0002` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0002] | Critical | Untested |
| 3 | `E2E-SESSION-0003` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0003] | Critical | Untested |
| 4 | `E2E-SESSION-0004` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0004] | Critical | Untested |
| 5 | `E2E-SESSION-0005` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0005] | Critical | Untested |
| 6 | `E2E-SESSION-0006` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0006] | Critical | Untested |
| 7 | `E2E-SESSION-0007` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0007] | Critical | Untested |
| 8 | `E2E-SESSION-0008` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0008] | Critical | Untested |
| 9 | `E2E-SESSION-0009` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0009] | Critical | Untested |
| 10 | `E2E-SESSION-0010` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0010] | Critical | Untested |
| 11 | `E2E-SESSION-0011` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0011] | Critical | Untested |
| 12 | `E2E-SESSION-0012` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0012] | Critical | Untested |
| 13 | `E2E-SESSION-0013` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0013] | Critical | Untested |
| 14 | `E2E-SESSION-0014` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0014] | Critical | Untested |
| 15 | `E2E-SESSION-0015` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0015] | Critical | Untested |
| 16 | `E2E-SESSION-0016` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0016] | Critical | Untested |
| 17 | `E2E-SESSION-0017` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0017] | Critical | Untested |
| 18 | `E2E-SESSION-0018` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0018] | Critical | Untested |
| 19 | `E2E-SESSION-0019` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0019] | Critical | Untested |
| 20 | `E2E-SESSION-0020` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0020] | Critical | Untested |
| 21 | `E2E-SESSION-0021` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0021] | Critical | Untested |
| 22 | `E2E-SESSION-0022` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0022] | Critical | Untested |
| 23 | `E2E-SESSION-0023` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0023] | Critical | Untested |
| 24 | `E2E-SESSION-0024` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0024] | Critical | Untested |
| 25 | `E2E-SESSION-0025` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0025] | Critical | Untested |
| 26 | `E2E-SESSION-0026` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0026] | Critical | Untested |
| 27 | `E2E-SESSION-0027` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0027] | Critical | Untested |
| 28 | `E2E-SESSION-0028` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0028] | Critical | Untested |
| 29 | `E2E-SESSION-0029` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0029] | Critical | Untested |
| 30 | `E2E-SESSION-0030` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0030] | Critical | Untested |
| 31 | `E2E-SESSION-0031` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0031] | Critical | Untested |
| 32 | `E2E-SESSION-0032` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0032] | Critical | Untested |
| 33 | `E2E-SESSION-0033` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0033] | Critical | Untested |
| 34 | `E2E-SESSION-0034` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0034] | Critical | Untested |
| 35 | `E2E-SESSION-0035` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0035] | Critical | Untested |
| 36 | `E2E-SESSION-0036` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0036] | Critical | Untested |
| 37 | `E2E-SESSION-0037` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0037] | Critical | Untested |
| 38 | `E2E-SESSION-0038` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0038] | Critical | Untested |
| 39 | `E2E-SESSION-0039` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0039] | Critical | Untested |
| 40 | `E2E-SESSION-0040` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0040] | Critical | Untested |
| 41 | `E2E-SESSION-0041` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0041] | Critical | Untested |
| 42 | `E2E-SESSION-0042` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0042] | Critical | Untested |
| 43 | `E2E-SESSION-0043` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0043] | Critical | Untested |
| 44 | `E2E-SESSION-0044` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0044] | Critical | Untested |
| 45 | `E2E-SESSION-0045` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0045] | Critical | Untested |
| 46 | `E2E-SESSION-0046` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0046] | Major | Untested |
| 47 | `E2E-SESSION-0047` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0047] | Major | Untested |
| 48 | `E2E-SESSION-0048` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0048] | Major | Untested |
| 49 | `E2E-SESSION-0049` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0049] | Major | Untested |
| 50 | `E2E-SESSION-0050` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0050] | Major | Untested |
| 51 | `E2E-SESSION-0051` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0051] | Critical | Untested |
| 52 | `E2E-SESSION-0052` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0052] | Critical | Untested |
| 53 | `E2E-SESSION-0053` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0053] | Critical | Untested |
| 54 | `E2E-SESSION-0054` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0054] | Critical | Untested |
| 55 | `E2E-SESSION-0055` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0055] | Critical | Untested |
| 56 | `E2E-SESSION-0056` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0056] | Critical | Untested |
| 57 | `E2E-SESSION-0057` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0057] | Critical | Untested |
| 58 | `E2E-SESSION-0058` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0058] | Critical | Untested |
| 59 | `E2E-SESSION-0059` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0059] | Critical | Untested |
| 60 | `E2E-SESSION-0060` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0060] | Critical | Untested |
| 61 | `E2E-SESSION-0061` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0061] | Critical | Untested |
| 62 | `E2E-SESSION-0062` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0062] | Critical | Untested |
| 63 | `E2E-SESSION-0063` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0063] | Critical | Untested |
| 64 | `E2E-SESSION-0064` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0064] | Critical | Untested |
| 65 | `E2E-SESSION-0065` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0065] | Critical | Untested |
| 66 | `E2E-SESSION-0066` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0066] | Critical | Untested |
| 67 | `E2E-SESSION-0067` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0067] | Critical | Untested |
| 68 | `E2E-SESSION-0068` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0068] | Critical | Untested |
| 69 | `E2E-SESSION-0069` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0069] | Critical | Untested |
| 70 | `E2E-SESSION-0070` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0070] | Critical | Untested |
| 71 | `E2E-SESSION-0071` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0071] | Critical | Untested |
| 72 | `E2E-SESSION-0072` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0072] | Critical | Untested |
| 73 | `E2E-SESSION-0073` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0073] | Critical | Untested |
| 74 | `E2E-SESSION-0074` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0074] | Critical | Untested |
| 75 | `E2E-SESSION-0075` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0075] | Critical | Untested |
| 76 | `E2E-SESSION-0076` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0076] | Critical | Untested |
| 77 | `E2E-SESSION-0077` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0077] | Critical | Untested |
| 78 | `E2E-SESSION-0078` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0078] | Critical | Untested |
| 79 | `E2E-SESSION-0079` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0079] | Critical | Untested |
| 80 | `E2E-SESSION-0080` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0080] | Critical | Untested |
| 81 | `E2E-SESSION-0081` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0081] | Major | Untested |
| 82 | `E2E-SESSION-0082` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0082] | Major | Untested |
| 83 | `E2E-SESSION-0083` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0083] | Major | Untested |
| 84 | `E2E-SESSION-0084` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0084] | Major | Untested |
| 85 | `E2E-SESSION-0085` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0085] | Major | Untested |
| 86 | `E2E-SESSION-0086` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0086] | Critical | Untested |
| 87 | `E2E-SESSION-0087` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0087] | Critical | Untested |
| 88 | `E2E-SESSION-0088` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0088] | Critical | Untested |
| 89 | `E2E-SESSION-0089` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0089] | Critical | Untested |
| 90 | `E2E-SESSION-0090` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0090] | Critical | Untested |
| 91 | `E2E-SESSION-0091` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0091] | Major | Untested |
| 92 | `E2E-SESSION-0092` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0092] | Major | Untested |
| 93 | `E2E-SESSION-0093` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0093] | Major | Untested |
| 94 | `E2E-SESSION-0094` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0094] | Major | Untested |
| 95 | `E2E-SESSION-0095` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0095] | Major | Untested |
| 96 | `E2E-SESSION-0096` | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0096] | Major | Untested |
| 97 | `E2E-SESSION-0097` | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0097] | Major | Untested |
| 98 | `E2E-SESSION-0098` | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0098] | Major | Untested |
| 99 | `E2E-SESSION-0099` | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0099] | Major | Untested |
| 100 | `E2E-SESSION-0100` | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-SESSION-0001 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0001 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me (POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200 |
| 8 | **Kết quả mong đợi** | localStorage lưu jamesthew_token; cookie refreshToken (HttpOnly, Path=/api/auth) được lưu; sau F5, AuthContext gọi /api/auth/me qua Gateway và giữ nguyên phiên đăng nhập. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 2. E2E-SESSION-0002 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0002 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me (POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me': ngoài kết quả chính (localStorage lưu jamesthew_token; cookie refreshToken (HttpOnly, Path=/api/auth) được lưu; sau F5, AuthContext gọi /api/auth/me qua Gateway và giữ nguyên phiên đăng nhập.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 3. E2E-SESSION-0003 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0003 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me (POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200 |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: localStorage lưu jamesthew_token; cookie refreshToken (HttpOnly, Path=/api/auth) được lưu; sau F5, AuthContext gọi /api/auth/me qua Gateway và giữ nguyên phiên đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 4. E2E-SESSION-0004 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0004 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me (POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200 |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: localStorage lưu jamesthew_token; cookie refreshToken (HttpOnly, Path=/api/auth) được lưu; sau F5, AuthContext gọi /api/auth/me qua Gateway và giữ nguyên phiên đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 5. E2E-SESSION-0005 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0005 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me [E2E-SESSION-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Đăng nhập bằng Email + Mật khẩu -> nhận JWT + HttpOnly cookie -> F5 khôi phục phiên qua GET /api/auth/me (POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); POST /api/auth/login -> 200; F5 reload -> GET /api/auth/me -> 200 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: localStorage lưu jamesthew_token; cookie refreshToken (HttpOnly, Path=/api/auth) được lưu; sau F5, AuthContext gọi /api/auth/me qua Gateway và giữ nguyên phiên đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 6. E2E-SESSION-0006 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0006 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN (emailOrUsername='chef_james' / 'admin' / 'member01') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); emailOrUsername='chef_james' / 'admin' / 'member01' |
| 8 | **Kết quả mong đợi** | Điều hướng đúng đích mặc định theo role ('/' cho MEMBER, '/chef' cho CHEF, '/admin' cho ADMIN); Navbar hiển thị đúng quyền hạn. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 7. E2E-SESSION-0007 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0007 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN (emailOrUsername='chef_james' / 'admin' / 'member01') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); emailOrUsername='chef_james' / 'admin' / 'member01' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN': ngoài kết quả chính (Điều hướng đúng đích mặc định theo role ('/' cho MEMBER, '/chef' cho CHEF, '/admin' cho ADMIN); Navbar hiển thị đúng quyền hạn.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 8. E2E-SESSION-0008 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0008 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN (emailOrUsername='chef_james' / 'admin' / 'member01') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); emailOrUsername='chef_james' / 'admin' / 'member01' |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Điều hướng đúng đích mặc định theo role ('/' cho MEMBER, '/chef' cho CHEF, '/admin' cho ADMIN); Navbar hiển thị đúng quyền hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 9. E2E-SESSION-0009 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0009 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN (emailOrUsername='chef_james' / 'admin' / 'member01') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); emailOrUsername='chef_james' / 'admin' / 'member01' |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Điều hướng đúng đích mặc định theo role ('/' cho MEMBER, '/chef' cho CHEF, '/admin' cho ADMIN); Navbar hiển thị đúng quyền hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 10. E2E-SESSION-0010 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0010 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN [E2E-SESSION-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Đăng nhập bằng Username (không phải email) thành công cho cả 3 vai trò MEMBER, CHEF, ADMIN (emailOrUsername='chef_james' / 'admin' / 'member01') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); emailOrUsername='chef_james' / 'admin' / 'member01' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Điều hướng đúng đích mặc định theo role ('/' cho MEMBER, '/chef' cho CHEF, '/admin' cho ADMIN); Navbar hiển thị đúng quyền hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 11. E2E-SESSION-0011 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0011 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) (Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER |
| 8 | **Kết quả mong đợi** | ProtectedRoute lưu location.state.from; sau khi login thành công, trình duyệt tự chuyển về đúng /my-recipes?tab=tips và tải dữ liệu cá nhân. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 12. E2E-SESSION-0012 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0012 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) (Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash)': ngoài kết quả chính (ProtectedRoute lưu location.state.from; sau khi login thành công, trình duyệt tự chuyển về đúng /my-recipes?tab=tips và tải dữ liệu cá nhân.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 13. E2E-SESSION-0013 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0013 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) (Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: ProtectedRoute lưu location.state.from; sau khi login thành công, trình duyệt tự chuyển về đúng /my-recipes?tab=tips và tải dữ liệu cá nhân. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 14. E2E-SESSION-0014 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0014 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) (Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash)': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: ProtectedRoute lưu location.state.from; sau khi login thành công, trình duyệt tự chuyển về đúng /my-recipes?tab=tips và tải dữ liệu cá nhân. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 15. E2E-SESSION-0015 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0015 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) [E2E-SESSION-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Truy cập trang bảo vệ khi chưa đăng nhập -> Redirect /login -> Đăng nhập xong quay lại đúng URL ban đầu (kèm query & hash) (Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Guest mở /my-recipes?tab=tips -> /login -> đăng nhập MEMBER |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: ProtectedRoute lưu location.state.from; sau khi login thành công, trình duyệt tự chuyển về đúng /my-recipes?tab=tips và tải dữ liệu cá nhân. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 16. E2E-SESSION-0016 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0016 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) (JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile |
| 8 | **Kết quả mong đợi** | Interceptor api.js bắt 401, tự động gửi POST /api/auth/refresh-token kèm cookie HttpOnly qua Gateway, nhận JWT mới + cookie xoay vòng mới, rồi retry GET /api/users/profile thành công mà người dùng không hề thấy gián đoạn. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 17. E2E-SESSION-0017 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0017 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) (JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200)': ngoài kết quả chính (Interceptor api.js bắt 401, tự động gửi POST /api/auth/refresh-token kèm cookie HttpOnly qua Gateway, nhận JWT mới + cookie xoay vòng mới, rồi retry GET /api/users/profile thành công mà người dùng không hề thấy gián đoạn.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 18. E2E-SESSION-0018 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0018 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) (JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Interceptor api.js bắt 401, tự động gửi POST /api/auth/refresh-token kèm cookie HttpOnly qua Gateway, nhận JWT mới + cookie xoay vòng mới, rồi retry GET /api/users/profile thành công mà người dùng không hề thấy gián đoạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 19. E2E-SESSION-0019 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0019 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) (JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200)': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Interceptor api.js bắt 401, tự động gửi POST /api/auth/refresh-token kèm cookie HttpOnly qua Gateway, nhận JWT mới + cookie xoay vòng mới, rồi retry GET /api/users/profile thành công mà người dùng không hề thấy gián đoạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 20. E2E-SESSION-0020 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0020 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) [E2E-SESSION-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Silent Refresh tự động khi Access Token hết hạn giữa phiên làm việc (API trả 401 -> POST /api/auth/refresh-token -> retry 200) (JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); JWT hết hạn; cookie refreshToken còn hạn 7 ngày; mở /profile gọi GET /api/users/profile |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Interceptor api.js bắt 401, tự động gửi POST /api/auth/refresh-token kèm cookie HttpOnly qua Gateway, nhận JWT mới + cookie xoay vòng mới, rồi retry GET /api/users/profile thành công mà người dùng không hề thấy gián đoạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 21. E2E-SESSION-0021 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0021 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới (Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Bản ghi token cũ được đánh dấu RevokedAt != null (và ReplacedByToken trỏ sang token mới); cookie trên trình duyệt cập nhật giá trị mới. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 22. E2E-SESSION-0022 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0022 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới (Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới': ngoài kết quả chính (Bản ghi token cũ được đánh dấu RevokedAt != null (và ReplacedByToken trỏ sang token mới); cookie trên trình duyệt cập nhật giá trị mới.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 23. E2E-SESSION-0023 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0023 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới (Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Bản ghi token cũ được đánh dấu RevokedAt != null (và ReplacedByToken trỏ sang token mới); cookie trên trình duyệt cập nhật giá trị mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 24. E2E-SESSION-0024 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0024 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới (Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Bản ghi token cũ được đánh dấu RevokedAt != null (và ReplacedByToken trỏ sang token mới); cookie trên trình duyệt cập nhật giá trị mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 25. E2E-SESSION-0025 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0025 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới [E2E-SESSION-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Token Rotation trên SQL: mỗi lần refresh thành công thu hồi RefreshToken cũ và cấp cặp RefreshToken mới (Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Kiểm tra bảng RefreshTokens trong JamesThewDb trước và sau POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Bản ghi token cũ được đánh dấu RevokedAt != null (và ReplacedByToken trỏ sang token mới); cookie trên trình duyệt cập nhật giá trị mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 26. E2E-SESSION-0026 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0026 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) ( Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace);  Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Identity service từ chối 401 Unauthorized, xóa cookie refreshToken (Path=/api/auth) và vô hiệu hóa chuỗi token nghi bị đánh cắp. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 27. E2E-SESSION-0027 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0027 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) ( Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit);  Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection)': ngoài kết quả chính (Identity service từ chối 401 Unauthorized, xóa cookie refreshToken (Path=/api/auth) và vô hiệu hóa chuỗi token nghi bị đánh cắp.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 28. E2E-SESSION-0028 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0028 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) ( Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration);  Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Identity service từ chối 401 Unauthorized, xóa cookie refreshToken (Path=/api/auth) và vô hiệu hóa chuỗi token nghi bị đánh cắp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 29. E2E-SESSION-0029 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0029 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) ( Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check);  Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection)': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Identity service từ chối 401 Unauthorized, xóa cookie refreshToken (Path=/api/auth) và vô hiệu hóa chuỗi token nghi bị đánh cắp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 30. E2E-SESSION-0030 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0030 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) [E2E-SESSION-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Chống phát lại Refresh Token cũ đã xoay vòng (Refresh Token Reuse Detection) ( Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check);  Cố tình gửi lại giá trị cookie refreshToken cũ đã bị rotate lên POST /api/auth/refresh-token |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Identity service từ chối 401 Unauthorized, xóa cookie refreshToken (Path=/api/auth) và vô hiệu hóa chuỗi token nghi bị đánh cắp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 31. E2E-SESSION-0031 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0031 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn (Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification) |
| 8 | **Kết quả mong đợi** | Trình duyệt chỉ gửi ĐÚNG 1 request POST /api/auth/refresh-token (tránh lỗi race condition xoay vòng token ở server!); cả 3 request đa service đều retry thành công bằng JWT mới. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 32. E2E-SESSION-0032 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0032 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn (Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn': ngoài kết quả chính (Trình duyệt chỉ gửi ĐÚNG 1 request POST /api/auth/refresh-token (tránh lỗi race condition xoay vòng token ở server!); cả 3 request đa service đều retry thành công bằng JWT mới.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 33. E2E-SESSION-0033 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0033 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn (Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification) |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Trình duyệt chỉ gửi ĐÚNG 1 request POST /api/auth/refresh-token (tránh lỗi race condition xoay vòng token ở server!); cả 3 request đa service đều retry thành công bằng JWT mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 34. E2E-SESSION-0034 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0034 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn (Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification) |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Trình duyệt chỉ gửi ĐÚNG 1 request POST /api/auth/refresh-token (tránh lỗi race condition xoay vòng token ở server!); cả 3 request đa service đều retry thành công bằng JWT mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 35. E2E-SESSION-0035 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0035 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn [E2E-SESSION-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Hàng đợi Single-Flight (`refreshTokenPromise`): 5 API gọi song song từ nhiều microservice cùng gặp JWT hết hạn (Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Đồng thời gọi /api/users/profile (Identity), /api/recipes/my-recipes (Catalog), /api/notifications/summary (Notification) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Trình duyệt chỉ gửi ĐÚNG 1 request POST /api/auth/refresh-token (tránh lỗi race condition xoay vòng token ở server!); cả 3 request đa service đều retry thành công bằng JWT mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 36. E2E-SESSION-0036 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0036 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ (Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile |
| 8 | **Kết quả mong đợi** | POST /api/auth/refresh-token trả 401 + xóa cookie; api.js xóa jamesthew_token khỏi localStorage; lần tải/chuyển route bảo vệ đưa người dùng về /login. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 37. E2E-SESSION-0037 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0037 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ (Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ': ngoài kết quả chính (POST /api/auth/refresh-token trả 401 + xóa cookie; api.js xóa jamesthew_token khỏi localStorage; lần tải/chuyển route bảo vệ đưa người dùng về /login.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 38. E2E-SESSION-0038 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0038 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ (Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: POST /api/auth/refresh-token trả 401 + xóa cookie; api.js xóa jamesthew_token khỏi localStorage; lần tải/chuyển route bảo vệ đưa người dùng về /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 39. E2E-SESSION-0039 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0039 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ (Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: POST /api/auth/refresh-token trả 401 + xóa cookie; api.js xóa jamesthew_token khỏi localStorage; lần tải/chuyển route bảo vệ đưa người dùng về /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 40. E2E-SESSION-0040 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0040 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ [E2E-SESSION-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Refresh Token hết hạn hoặc bị thu hồi trên server: xóa token client và buộc xác thực lại khi vào route bảo vệ (Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Cả JWT lẫn RefreshToken đều hết hạn -> thao tác trên /profile |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: POST /api/auth/refresh-token trả 401 + xóa cookie; api.js xóa jamesthew_token khỏi localStorage; lần tải/chuyển route bảo vệ đưa người dùng về /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 41. E2E-SESSION-0041 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0041 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token (Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: AuthContext.logout() hiện gỡ FCM token và xóa localStorage nhưng chưa gọi POST /api/auth/revoke-token; case này kiểm chứng cả hành vi UI đăng xuất lẫn kiểm tra trực tiếp endpoint /api/auth/revoke-token xóa cookie & revoke DB. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 42. E2E-SESSION-0042 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0042 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token (Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token': ngoài kết quả chính (Kiểm toán Senior QA: AuthContext.logout() hiện gỡ FCM token và xóa localStorage nhưng chưa gọi POST /api/auth/revoke-token; case này kiểm chứng cả hành vi UI đăng xuất lẫn kiểm tra trực tiếp endpoint /api/auth/revoke-token xóa cookie & revoke DB.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 43. E2E-SESSION-0043 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0043 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token (Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Kiểm toán Senior QA: AuthContext.logout() hiện gỡ FCM token và xóa localStorage nhưng chưa gọi POST /api/auth/revoke-token; case này kiểm chứng cả hành vi UI đăng xuất lẫn kiểm tra trực tiếp endpoint /api/auth/revoke-token xóa cookie & revoke DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 44. E2E-SESSION-0044 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0044 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token (Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Kiểm toán Senior QA: AuthContext.logout() hiện gỡ FCM token và xóa localStorage nhưng chưa gọi POST /api/auth/revoke-token; case này kiểm chứng cả hành vi UI đăng xuất lẫn kiểm tra trực tiếp endpoint /api/auth/revoke-token xóa cookie & revoke DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 45. E2E-SESSION-0045 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0045 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token [E2E-SESSION-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Kiểm toán bảo mật E2E khi Logout: đối chiếu client xóa localStorage vs server thu hồi cookie tại POST /api/auth/revoke-token (Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Người dùng nhấn Sign Out trên UserMenu -> kiểm tra bảng RefreshTokens và cookie trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Kiểm toán Senior QA: AuthContext.logout() hiện gỡ FCM token và xóa localStorage nhưng chưa gọi POST /api/auth/revoke-token; case này kiểm chứng cả hành vi UI đăng xuất lẫn kiểm tra trực tiếp endpoint /api/auth/revoke-token xóa cookie & revoke DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 46. E2E-SESSION-0046 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0046 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage (User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out |
| 8 | **Kết quả mong đợi** | DELETE /api/notifications/device-tokens?token=... đi qua Gateway tới notification-service kèm header Authorization: Bearer hợp lệ và xóa bản ghi token thành công. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 47. E2E-SESSION-0047 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0047 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage (User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage': ngoài kết quả chính (DELETE /api/notifications/device-tokens?token=... đi qua Gateway tới notification-service kèm header Authorization: Bearer hợp lệ và xóa bản ghi token thành công.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 48. E2E-SESSION-0048 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0048 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage (User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: DELETE /api/notifications/device-tokens?token=... đi qua Gateway tới notification-service kèm header Authorization: Bearer hợp lệ và xóa bản ghi token thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 49. E2E-SESSION-0049 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0049 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage (User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: DELETE /api/notifications/device-tokens?token=... đi qua Gateway tới notification-service kèm header Authorization: Bearer hợp lệ và xóa bản ghi token thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 50. E2E-SESSION-0050 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0050 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage [E2E-SESSION-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Thu hồi Device Token Web Push khi Logout không bị lỗi 401 nhờ truyền tường minh authToken trước khi xóa localStorage (User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); User đã bật Web Push (có jamesthew_fcm_token) -> bấm Sign Out |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: DELETE /api/notifications/device-tokens?token=... đi qua Gateway tới notification-service kèm header Authorization: Bearer hợp lệ và xóa bản ghi token thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 51. E2E-SESSION-0051 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0051 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` (MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast |
| 8 | **Kết quả mong đợi** | UI chặn bằng ForbiddenPage (403); gọi API trực tiếp qua Gateway bằng JWT MEMBER đều nhận 403 Forbidden ở tất cả microservice đích. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 52. E2E-SESSION-0052 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0052 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` (MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`': ngoài kết quả chính (UI chặn bằng ForbiddenPage (403); gọi API trực tiếp qua Gateway bằng JWT MEMBER đều nhận 403 Forbidden ở tất cả microservice đích.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 53. E2E-SESSION-0053 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0053 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` (MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: UI chặn bằng ForbiddenPage (403); gọi API trực tiếp qua Gateway bằng JWT MEMBER đều nhận 403 Forbidden ở tất cả microservice đích. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 54. E2E-SESSION-0054 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0054 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` (MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: UI chặn bằng ForbiddenPage (403); gọi API trực tiếp qua Gateway bằng JWT MEMBER đều nhận 403 Forbidden ở tất cả microservice đích. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 55. E2E-SESSION-0055 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0055 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` [E2E-SESSION-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Phân quyền xuyên tầng UI (`ProtectedRoute`) + Gateway (`GatewayTokenPropagationMiddleware`) + Microservice `[Authorize(Roles)]` (MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); MEMBER thử truy cập /admin UI và gọi trực tiếp GET /api/users/admin, POST /api/contests, POST /api/notifications/admin/broadcast |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: UI chặn bằng ForbiddenPage (403); gọi API trực tiếp qua Gateway bằng JWT MEMBER đều nhận 403 Forbidden ở tất cả microservice đích. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 56. E2E-SESSION-0056 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0056 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway (Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000 |
| 8 | **Kết quả mong đợi** | GatewayTokenPropagationMiddleware ghi đè/lọc sạch header giả mạo dựa trên chữ ký JWT thật; không thể leo thang đặc quyền sang bất kỳ microservice nào. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 57. E2E-SESSION-0057 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0057 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway (Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway': ngoài kết quả chính (GatewayTokenPropagationMiddleware ghi đè/lọc sạch header giả mạo dựa trên chữ ký JWT thật; không thể leo thang đặc quyền sang bất kỳ microservice nào.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 58. E2E-SESSION-0058 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0058 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway (Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000 |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: GatewayTokenPropagationMiddleware ghi đè/lọc sạch header giả mạo dựa trên chữ ký JWT thật; không thể leo thang đặc quyền sang bất kỳ microservice nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 59. E2E-SESSION-0059 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0059 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway (Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000 |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: GatewayTokenPropagationMiddleware ghi đè/lọc sạch header giả mạo dựa trên chữ ký JWT thật; không thể leo thang đặc quyền sang bất kỳ microservice nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 60. E2E-SESSION-0060 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0060 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway [E2E-SESSION-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Chống giả mạo header nội bộ `X-User-Id` / `X-User-Role` từ phía client bên ngoài gửi vào Gateway (Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Guest hoặc MEMBER gắn header X-User-Role: ADMIN và X-User-Id: 1 gửi tới Gateway :8000 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: GatewayTokenPropagationMiddleware ghi đè/lọc sạch header giả mạo dựa trên chữ ký JWT thật; không thể leo thang đặc quyền sang bất kỳ microservice nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 61. E2E-SESSION-0061 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0061 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service (Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification |
| 8 | **Kết quả mong đợi** | 100% microservice dùng chung Jwt__Key từ chối với HTTP 401 Unauthorized. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 62. E2E-SESSION-0062 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0062 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service (Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service': ngoài kết quả chính (100% microservice dùng chung Jwt__Key từ chối với HTTP 401 Unauthorized.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 63. E2E-SESSION-0063 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0063 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service (Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: 100% microservice dùng chung Jwt__Key từ chối với HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 64. E2E-SESSION-0064 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0064 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service (Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: 100% microservice dùng chung Jwt__Key từ chối với HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 65. E2E-SESSION-0065 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0065 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service [E2E-SESSION-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Từ chối JWT ký sai khóa hoặc sửa payload role='ADMIN' không khớp chữ ký HMAC-SHA256 trên toàn bộ 8 service (Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Tampered JWT gửi tới Identity, Catalog, Contest, Community, Media, Billing, Payment, Notification |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: 100% microservice dùng chung Jwt__Key từ chối với HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 66. E2E-SESSION-0066 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0066 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 (POST /api/users/change-password -> Logout -> POST /api/auth/login) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); POST /api/users/change-password -> Logout -> POST /api/auth/login |
| 8 | **Kết quả mong đợi** | BCrypt hash được cập nhật trong JamesThewDb; mật khẩu cũ trả 401; mật khẩu mới đăng nhập và cấp JWT mới bình thường. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 67. E2E-SESSION-0067 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0067 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 (POST /api/users/change-password -> Logout -> POST /api/auth/login) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); POST /api/users/change-password -> Logout -> POST /api/auth/login |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200': ngoài kết quả chính (BCrypt hash được cập nhật trong JamesThewDb; mật khẩu cũ trả 401; mật khẩu mới đăng nhập và cấp JWT mới bình thường.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 68. E2E-SESSION-0068 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0068 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 (POST /api/users/change-password -> Logout -> POST /api/auth/login) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); POST /api/users/change-password -> Logout -> POST /api/auth/login |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: BCrypt hash được cập nhật trong JamesThewDb; mật khẩu cũ trả 401; mật khẩu mới đăng nhập và cấp JWT mới bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 69. E2E-SESSION-0069 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0069 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 (POST /api/users/change-password -> Logout -> POST /api/auth/login) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); POST /api/users/change-password -> Logout -> POST /api/auth/login |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: BCrypt hash được cập nhật trong JamesThewDb; mật khẩu cũ trả 401; mật khẩu mới đăng nhập và cấp JWT mới bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 70. E2E-SESSION-0070 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0070 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 [E2E-SESSION-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Đổi mật khẩu thành công trên /profile -> Đăng xuất -> Mật khẩu cũ bị từ chối 401, mật khẩu mới đăng nhập 200 (POST /api/users/change-password -> Logout -> POST /api/auth/login) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); POST /api/users/change-password -> Logout -> POST /api/auth/login |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: BCrypt hash được cập nhật trong JamesThewDb; mật khẩu cũ trả 401; mật khẩu mới đăng nhập và cấp JWT mới bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 71. E2E-SESSION-0071 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0071 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` (Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại |
| 8 | **Kết quả mong đợi** | JWT mới mang claim role='CHEF'; user 105 truy cập được /chef, gọi được Media upload-ticket và Catalog recipe CRUD, đồng thời đọc toàn bộ Paid catalog miễn phí. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 72. E2E-SESSION-0072 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0072 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` (Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`': ngoài kết quả chính (JWT mới mang claim role='CHEF'; user 105 truy cập được /chef, gọi được Media upload-ticket và Catalog recipe CRUD, đồng thời đọc toàn bộ Paid catalog miễn phí.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 73. E2E-SESSION-0073 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0073 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` (Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: JWT mới mang claim role='CHEF'; user 105 truy cập được /chef, gọi được Media upload-ticket và Catalog recipe CRUD, đồng thời đọc toàn bộ Paid catalog miễn phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 74. E2E-SESSION-0074 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0074 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` (Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: JWT mới mang claim role='CHEF'; user 105 truy cập được /chef, gọi được Media upload-ticket và Catalog recipe CRUD, đồng thời đọc toàn bộ Paid catalog miễn phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 75. E2E-SESSION-0075 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0075 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` [E2E-SESSION-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Admin nâng cấp vai trò người dùng từ MEMBER lên CHEF (`PUT /api/users/admin/{id}/role`) -> User làm mới phiên nhận quyền `/chef` (Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Admin đổi role user 105 thành CHEF -> user 105 refresh token / đăng nhập lại |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: JWT mới mang claim role='CHEF'; user 105 truy cập được /chef, gọi được Media upload-ticket và Catalog recipe CRUD, đồng thời đọc toàn bộ Paid catalog miễn phí. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 76. E2E-SESSION-0076 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0076 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực (Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example' |
| 8 | **Kết quả mong đợi** | Trình duyệt luôn ở lại origin nội bộ của ứng dụng, không bao giờ chuyển hướng ra tên miền ngoài. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 77. E2E-SESSION-0077 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0077 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực (Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực': ngoài kết quả chính (Trình duyệt luôn ở lại origin nội bộ của ứng dụng, không bao giờ chuyển hướng ra tên miền ngoài.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 78. E2E-SESSION-0078 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0078 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực (Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example' |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Trình duyệt luôn ở lại origin nội bộ của ứng dụng, không bao giờ chuyển hướng ra tên miền ngoài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 79. E2E-SESSION-0079 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0079 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực (Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example' |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Trình duyệt luôn ở lại origin nội bộ của ứng dụng, không bao giờ chuyển hướng ra tên miền ngoài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 80. E2E-SESSION-0080 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0080 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực [E2E-SESSION-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Chống Open Redirect xuyên luồng ProtectedRoute -> /login -> redirect sau xác thực (Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example') qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Cố truyền returnLocation '//evil.example' hoặc 'https://evil.example' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Trình duyệt luôn ở lại origin nội bộ của ứng dụng, không bao giờ chuyển hướng ra tên miền ngoài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 81. E2E-SESSION-0081 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0081 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token (POST /api/auth/login trả 401) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); POST /api/auth/login trả 401 |
| 8 | **Kết quả mong đợi** | api.js nhận diện isAuthEndpoint=true nên KHÔNG gọi /api/auth/refresh-token; LoginPage hiện lỗi ngay lập tức. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 82. E2E-SESSION-0082 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0082 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token (POST /api/auth/login trả 401) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); POST /api/auth/login trả 401 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token': ngoài kết quả chính (api.js nhận diện isAuthEndpoint=true nên KHÔNG gọi /api/auth/refresh-token; LoginPage hiện lỗi ngay lập tức.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 83. E2E-SESSION-0083 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0083 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token (POST /api/auth/login trả 401) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); POST /api/auth/login trả 401 |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: api.js nhận diện isAuthEndpoint=true nên KHÔNG gọi /api/auth/refresh-token; LoginPage hiện lỗi ngay lập tức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 84. E2E-SESSION-0084 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0084 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token (POST /api/auth/login trả 401) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); POST /api/auth/login trả 401 |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: api.js nhận diện isAuthEndpoint=true nên KHÔNG gọi /api/auth/refresh-token; LoginPage hiện lỗi ngay lập tức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 85. E2E-SESSION-0085 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0085 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token [E2E-SESSION-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Đăng nhập sai mật khẩu liên tiếp -> hiển thị đúng thông báo 401 mà không kích hoạt nhầm interceptor refresh-token (POST /api/auth/login trả 401) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); POST /api/auth/login trả 401 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: api.js nhận diện isAuthEndpoint=true nên KHÔNG gọi /api/auth/refresh-token; LoginPage hiện lỗi ngay lập tức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 86. E2E-SESSION-0086 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0086 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway (Context A và Context B thao tác đồng thời) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Context A và Context B thao tác đồng thời |
| 8 | **Kết quả mong đợi** | Không bao giờ rò rỉ dữ liệu hồ sơ, thông báo SignalR hay cookie refresh giữa Context A và Context B. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 87. E2E-SESSION-0087 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0087 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway (Context A và Context B thao tác đồng thời) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Context A và Context B thao tác đồng thời |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway': ngoài kết quả chính (Không bao giờ rò rỉ dữ liệu hồ sơ, thông báo SignalR hay cookie refresh giữa Context A và Context B.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 88. E2E-SESSION-0088 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0088 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway (Context A và Context B thao tác đồng thời) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Context A và Context B thao tác đồng thời |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Không bao giờ rò rỉ dữ liệu hồ sơ, thông báo SignalR hay cookie refresh giữa Context A và Context B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 89. E2E-SESSION-0089 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0089 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway (Context A và Context B thao tác đồng thời) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Context A và Context B thao tác đồng thời |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Không bao giờ rò rỉ dữ liệu hồ sơ, thông báo SignalR hay cookie refresh giữa Context A và Context B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 90. E2E-SESSION-0090 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0090 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway [E2E-SESSION-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Cô lập phiên giữa 2 hồ sơ trình duyệt (User A là MEMBER, User B là ADMIN) hoạt động song song trên cùng Gateway (Context A và Context B thao tác đồng thời) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Context A và Context B thao tác đồng thời |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Không bao giờ rò rỉ dữ liệu hồ sơ, thông báo SignalR hay cookie refresh giữa Context A và Context B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 91. E2E-SESSION-0091 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0091 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai (Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service |
| 8 | **Kết quả mong đợi** | Các trang do catalog-service, contest-service, community-service phục vụ vẫn xác thực JWT cục bộ và trả dữ liệu bình thường qua Gateway! Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 92. E2E-SESSION-0092 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0092 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai (Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai': ngoài kết quả chính (Các trang do catalog-service, contest-service, community-service phục vụ vẫn xác thực JWT cục bộ và trả dữ liệu bình thường qua Gateway!), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 93. E2E-SESSION-0093 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0093 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai (Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Các trang do catalog-service, contest-service, community-service phục vụ vẫn xác thực JWT cục bộ và trả dữ liệu bình thường qua Gateway! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 94. E2E-SESSION-0094 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0094 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai (Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Các trang do catalog-service, contest-service, community-service phục vụ vẫn xác thực JWT cục bộ và trả dữ liệu bình thường qua Gateway! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 95. E2E-SESSION-0095 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0095 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai [E2E-SESSION-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Khả năng chịu lỗi khi Identity service (`backend:5000`) tạm khởi động lại giữa phiên đọc Catalog công khai (Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); Dừng backend 10s trong khi người dùng có JWT còn hạn đang duyệt /recipes trên catalog-service |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Các trang do catalog-service, contest-service, community-service phục vụ vẫn xác thực JWT cục bộ và trả dữ liệu bình thường qua Gateway! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 96. E2E-SESSION-0096 — Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0096 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)': Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace).<br>2. Thực thi kịch bản: Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice (JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (Browser <-> Gateway <-> Identity & Downstream)' (Chromium 1280x800; HttpOnly cookie + Bearer JWT trace); JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn) |
| 8 | **Kết quả mong đợi** | Hành vi chấp nhận/từ chối 401 nhất quán giữa Gateway và các downstream services, kích hoạt silent refresh trơn tru. Bảng RefreshTokens trên JamesThewDb, cookie trình duyệt và trạng thái AuthContext đồng bộ chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 97. E2E-SESSION-0097 — Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0097 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service': Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit).<br>2. Thực thi kịch bản: Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice (JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chống Giả mạo Header & Ranh giới Ủy quyền Xuyên Service' (GatewayTokenPropagationMiddleware + downstream [Authorize] audit); JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice': ngoài kết quả chính (Hành vi chấp nhận/từ chối 401 nhất quán giữa Gateway và các downstream services, kích hoạt silent refresh trơn tru.), xác minh mọi nỗ lực gửi kèm X-User-Role/X-User-Id giả mạo hoặc token không đủ quyền đều bị Gateway và microservice chặn đúng ranh giới 401/403. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 98. E2E-SESSION-0098 — Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0098 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)': Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration).<br>2. Thực thi kịch bản: Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice (JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Độ trễ Mạng 350ms & Khôi phục Phiên sau Reload (F5 / Cold Tab)' (350ms network RTT + browser F5 / multi-tab hydration); JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn) |
| 8 | **Kết quả mong đợi** | Dưới độ trễ mạng 350ms và tải lại trang F5: không xảy ra nháy redirect sai hay mất phiên hợp lệ; hoàn tất chuẩn xác: Hành vi chấp nhận/từ chối 401 nhất quán giữa Gateway và các downstream services, kích hoạt silent refresh trơn tru. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 99. E2E-SESSION-0099 — Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0099 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)': Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check).<br>2. Thực thi kịch bản: Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice (JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Yêu cầu & Xoay vòng Token (Single-Flight / Replay)' (Parallel API burst + token rotation/replay check); JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn) |
| 8 | **Kết quả mong đợi** | Khi nhiều request tới đồng thời trong lúc thực thi 'Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice': cơ chế single-flight và kiểm tra thu hồi RefreshToken chống race condition tuyệt đối, đảm bảo: Hành vi chấp nhận/từ chối 401 nhất quán giữa Gateway và các downstream services, kích hoạt silent refresh trơn tru. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |

### 100. E2E-SESSION-0100 — Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-SESSION-0100 |
| 3 | **Tên kiểm thử** | Hành trình Phiên đăng nhập [Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage] — Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice [E2E-SESSION-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E vòng đời phiên xác thực và phân quyền ở nhánh 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage': Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh kiểm thử 'Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check).<br>2. Thực thi kịch bản: Kiểm tra đồng bộ thời gian hết hạn `ExpiresAt` của JWT và xử lý lệch đồng hồ nhỏ (ClockSkew) giữa Gateway và các microservice (JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn)) qua UI và API Gateway :8000.<br>3. Kiểm tra HTTP status, cookie HttpOnly, localStorage, SQL RefreshTokens và giao diện. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khung nhìn Mobile 360x800 & Kiểm toán Không Rò rỉ Bí mật ra Log/Storage' (Mobile 360x800; console/storage/log secret scrub check); JWT sát thời điểm hết hạn (còn 5s và vừa quá hạn) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: điều hướng/form hoạt động mượt không tràn ngang, mật khẩu và refreshToken HttpOnly không bao giờ lộ ra JS/console/logs, và đạt kết quả: Hành vi chấp nhận/từ chối 401 nhất quán giữa Gateway và các downstream services, kích hoạt silent refresh trơn tru. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: LoginPage.jsx & AuthContext.jsx & api.js -> Gateway -> AuthController (login, me, refresh-token, revoke-token) & ProtectedRoute. |
