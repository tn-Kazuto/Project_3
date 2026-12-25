# E2E-RECIPE — Hành trình xuất bản Recipe kèm Upload Media 3 bước (Cloudinary Signed Ticket), xóa Cache Redis & thông báo VIP

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `MyRecipesPage`/`AdminDashboardPage` -> `mediaUpload.js` -> `media-service:5006` (`upload-ticket` & `complete`) + `backend:5000` (`/api/upload`) -> `catalog-service:5003` -> RabbitMQ `recipe.published` / `ChefRecipePublished` -> `notification-service:5007`
- **Mã nguồn đối chiếu:** `frontend/src/services/mediaUpload.js`, `services/media/Controllers/MediaController.cs`, `services/catalog/Services/RecipeCatalogService.cs`, `services/notification/Services/NotificationEventProcessor.cs`
- **Fixture & Topo kiểm thử:** Vé upload 15 phút (`410 Gone`), xác minh chữ ký Cloudinary, chống IDOR giữa 2 user, kiểm toán Dual Upload Path (`/api/upload` vs `/api/media/upload-ticket`), xóa cache Redis tức thì & đẩy alert VIP.
- **Tổng số test case:** **100** (`Critical`: 70 · `Major`: 25 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-RECIPE-0001` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0001] | Critical | Untested |
| 2 | `E2E-RECIPE-0002` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0002] | Critical | Untested |
| 3 | `E2E-RECIPE-0003` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0003] | Critical | Untested |
| 4 | `E2E-RECIPE-0004` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0004] | Critical | Untested |
| 5 | `E2E-RECIPE-0005` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0005] | Critical | Untested |
| 6 | `E2E-RECIPE-0006` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0006] | Critical | Untested |
| 7 | `E2E-RECIPE-0007` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0007] | Critical | Untested |
| 8 | `E2E-RECIPE-0008` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0008] | Critical | Untested |
| 9 | `E2E-RECIPE-0009` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0009] | Critical | Untested |
| 10 | `E2E-RECIPE-0010` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0010] | Critical | Untested |
| 11 | `E2E-RECIPE-0011` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0011] | Critical | Untested |
| 12 | `E2E-RECIPE-0012` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0012] | Critical | Untested |
| 13 | `E2E-RECIPE-0013` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0013] | Critical | Untested |
| 14 | `E2E-RECIPE-0014` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0014] | Critical | Untested |
| 15 | `E2E-RECIPE-0015` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0015] | Critical | Untested |
| 16 | `E2E-RECIPE-0016` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0016] | Critical | Untested |
| 17 | `E2E-RECIPE-0017` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0017] | Critical | Untested |
| 18 | `E2E-RECIPE-0018` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0018] | Critical | Untested |
| 19 | `E2E-RECIPE-0019` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0019] | Critical | Untested |
| 20 | `E2E-RECIPE-0020` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0020] | Critical | Untested |
| 21 | `E2E-RECIPE-0021` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0021] | Major | Untested |
| 22 | `E2E-RECIPE-0022` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0022] | Major | Untested |
| 23 | `E2E-RECIPE-0023` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0023] | Major | Untested |
| 24 | `E2E-RECIPE-0024` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0024] | Major | Untested |
| 25 | `E2E-RECIPE-0025` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0025] | Major | Untested |
| 26 | `E2E-RECIPE-0026` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0026] | Critical | Untested |
| 27 | `E2E-RECIPE-0027` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0027] | Critical | Untested |
| 28 | `E2E-RECIPE-0028` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0028] | Critical | Untested |
| 29 | `E2E-RECIPE-0029` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0029] | Critical | Untested |
| 30 | `E2E-RECIPE-0030` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0030] | Critical | Untested |
| 31 | `E2E-RECIPE-0031` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0031] | Critical | Untested |
| 32 | `E2E-RECIPE-0032` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0032] | Critical | Untested |
| 33 | `E2E-RECIPE-0033` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0033] | Critical | Untested |
| 34 | `E2E-RECIPE-0034` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0034] | Critical | Untested |
| 35 | `E2E-RECIPE-0035` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0035] | Critical | Untested |
| 36 | `E2E-RECIPE-0036` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0036] | Critical | Untested |
| 37 | `E2E-RECIPE-0037` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0037] | Critical | Untested |
| 38 | `E2E-RECIPE-0038` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0038] | Critical | Untested |
| 39 | `E2E-RECIPE-0039` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0039] | Critical | Untested |
| 40 | `E2E-RECIPE-0040` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0040] | Critical | Untested |
| 41 | `E2E-RECIPE-0041` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0041] | Critical | Untested |
| 42 | `E2E-RECIPE-0042` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0042] | Critical | Untested |
| 43 | `E2E-RECIPE-0043` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0043] | Critical | Untested |
| 44 | `E2E-RECIPE-0044` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0044] | Critical | Untested |
| 45 | `E2E-RECIPE-0045` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0045] | Critical | Untested |
| 46 | `E2E-RECIPE-0046` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0046] | Major | Untested |
| 47 | `E2E-RECIPE-0047` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0047] | Major | Untested |
| 48 | `E2E-RECIPE-0048` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0048] | Major | Untested |
| 49 | `E2E-RECIPE-0049` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0049] | Major | Untested |
| 50 | `E2E-RECIPE-0050` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0050] | Major | Untested |
| 51 | `E2E-RECIPE-0051` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0051] | Critical | Untested |
| 52 | `E2E-RECIPE-0052` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0052] | Critical | Untested |
| 53 | `E2E-RECIPE-0053` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0053] | Critical | Untested |
| 54 | `E2E-RECIPE-0054` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0054] | Critical | Untested |
| 55 | `E2E-RECIPE-0055` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0055] | Critical | Untested |
| 56 | `E2E-RECIPE-0056` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0056] | Minor | Untested |
| 57 | `E2E-RECIPE-0057` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0057] | Minor | Untested |
| 58 | `E2E-RECIPE-0058` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0058] | Minor | Untested |
| 59 | `E2E-RECIPE-0059` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0059] | Minor | Untested |
| 60 | `E2E-RECIPE-0060` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0060] | Minor | Untested |
| 61 | `E2E-RECIPE-0061` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0061] | Major | Untested |
| 62 | `E2E-RECIPE-0062` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0062] | Major | Untested |
| 63 | `E2E-RECIPE-0063` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0063] | Major | Untested |
| 64 | `E2E-RECIPE-0064` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0064] | Major | Untested |
| 65 | `E2E-RECIPE-0065` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0065] | Major | Untested |
| 66 | `E2E-RECIPE-0066` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0066] | Critical | Untested |
| 67 | `E2E-RECIPE-0067` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0067] | Critical | Untested |
| 68 | `E2E-RECIPE-0068` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0068] | Critical | Untested |
| 69 | `E2E-RECIPE-0069` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0069] | Critical | Untested |
| 70 | `E2E-RECIPE-0070` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0070] | Critical | Untested |
| 71 | `E2E-RECIPE-0071` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0071] | Major | Untested |
| 72 | `E2E-RECIPE-0072` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0072] | Major | Untested |
| 73 | `E2E-RECIPE-0073` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0073] | Major | Untested |
| 74 | `E2E-RECIPE-0074` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0074] | Major | Untested |
| 75 | `E2E-RECIPE-0075` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0075] | Major | Untested |
| 76 | `E2E-RECIPE-0076` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0076] | Critical | Untested |
| 77 | `E2E-RECIPE-0077` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0077] | Critical | Untested |
| 78 | `E2E-RECIPE-0078` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0078] | Critical | Untested |
| 79 | `E2E-RECIPE-0079` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0079] | Critical | Untested |
| 80 | `E2E-RECIPE-0080` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0080] | Critical | Untested |
| 81 | `E2E-RECIPE-0081` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0081] | Critical | Untested |
| 82 | `E2E-RECIPE-0082` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0082] | Critical | Untested |
| 83 | `E2E-RECIPE-0083` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0083] | Critical | Untested |
| 84 | `E2E-RECIPE-0084` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0084] | Critical | Untested |
| 85 | `E2E-RECIPE-0085` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0085] | Critical | Untested |
| 86 | `E2E-RECIPE-0086` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0086] | Critical | Untested |
| 87 | `E2E-RECIPE-0087` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0087] | Critical | Untested |
| 88 | `E2E-RECIPE-0088` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0088] | Critical | Untested |
| 89 | `E2E-RECIPE-0089` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0089] | Critical | Untested |
| 90 | `E2E-RECIPE-0090` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0090] | Critical | Untested |
| 91 | `E2E-RECIPE-0091` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0091] | Major | Untested |
| 92 | `E2E-RECIPE-0092` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0092] | Major | Untested |
| 93 | `E2E-RECIPE-0093` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0093] | Major | Untested |
| 94 | `E2E-RECIPE-0094` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0094] | Major | Untested |
| 95 | `E2E-RECIPE-0095` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0095] | Major | Untested |
| 96 | `E2E-RECIPE-0096` | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0096] | Critical | Untested |
| 97 | `E2E-RECIPE-0097` | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0097] | Critical | Untested |
| 98 | `E2E-RECIPE-0098` | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0098] | Critical | Untested |
| 99 | `E2E-RECIPE-0099` | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0099] | Critical | Untested |
| 100 | `E2E-RECIPE-0100` | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-RECIPE-0001 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0001 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` (1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); 1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes |
| 8 | **Kết quả mong đợi** | MediaDbContext ghi nhận ticket hoàn tất + phát Outbox `media.uploaded`; CatalogDbContext lưu Recipe với `secureUrl` HTTPS; công thức xuất hiện ngay trên `/recipes`. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 2. E2E-RECIPE-0002 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0002 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` (1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); 1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes |
| 8 | **Kết quả mong đợi** | Trên luồng 'Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: MediaDbContext ghi nhận ticket hoàn tất + phát Outbox `media.uploaded`; CatalogDbContext lưu Recipe với `secureUrl` HTTPS; công thức xuất hiện ngay trên `/recipes`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 3. E2E-RECIPE-0003 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0003 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` (1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); 1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: MediaDbContext ghi nhận ticket hoàn tất + phát Outbox `media.uploaded`; CatalogDbContext lưu Recipe với `secureUrl` HTTPS; công thức xuất hiện ngay trên `/recipes`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 4. E2E-RECIPE-0004 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0004 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` (1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); 1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: MediaDbContext ghi nhận ticket hoàn tất + phát Outbox `media.uploaded`; CatalogDbContext lưu Recipe với `secureUrl` HTTPS; công thức xuất hiện ngay trên `/recipes`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 5. E2E-RECIPE-0005 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0005 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` [E2E-RECIPE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Hành trình 3 bước Upload Ảnh/Video qua `media-service:5006` + Tạo Recipe mới trên `catalog-service:5003` (1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); 1) POST /api/media/upload-ticket -> 2) POST Cloudinary stub (`credentials:'omit'`) -> 3) POST /api/media/upload-ticket/{id}/complete -> 4) POST /api/recipes |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: MediaDbContext ghi nhận ticket hoàn tất + phát Outbox `media.uploaded`; CatalogDbContext lưu Recipe với `secureUrl` HTTPS; công thức xuất hiện ngay trên `/recipes`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 6. E2E-RECIPE-0006 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0006 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) (MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway |
| 8 | **Kết quả mong đợi** | Gateway chuyển `/api/upload` về `backend-cluster:5000` trả URL hợp lệ được `getSafeMediaUrl` chấp nhận (`/uploads/...` hoặc HTTPS), trong khi video dùng `/api/media/upload-ticket` qua `media-cluster:5006`; cả hai hiển thị chính xác trên `RecipeDetailPage`. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 7. E2E-RECIPE-0007 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0007 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) (MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway |
| 8 | **Kết quả mong đợi** | Trên luồng 'Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`)': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Gateway chuyển `/api/upload` về `backend-cluster:5000` trả URL hợp lệ được `getSafeMediaUrl` chấp nhận (`/uploads/...` hoặc HTTPS), trong khi video dùng `/api/media/upload-ticket` qua `media-cluster:5006`; cả hai hiển thị chính xác trên `RecipeDetailPage`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 8. E2E-RECIPE-0008 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0008 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) (MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`)': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Gateway chuyển `/api/upload` về `backend-cluster:5000` trả URL hợp lệ được `getSafeMediaUrl` chấp nhận (`/uploads/...` hoặc HTTPS), trong khi video dùng `/api/media/upload-ticket` qua `media-cluster:5006`; cả hai hiển thị chính xác trên `RecipeDetailPage`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 9. E2E-RECIPE-0009 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0009 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) (MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`)': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Gateway chuyển `/api/upload` về `backend-cluster:5000` trả URL hợp lệ được `getSafeMediaUrl` chấp nhận (`/uploads/...` hoặc HTTPS), trong khi video dùng `/api/media/upload-ticket` qua `media-cluster:5006`; cả hai hiển thị chính xác trên `RecipeDetailPage`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 10. E2E-RECIPE-0010 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0010 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) [E2E-RECIPE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Kiểm toán Kiến trúc Kép (Dual Upload Path): Upload ảnh bìa trên `MyRecipesPage` (`POST /api/upload` -> `backend:5000`) vs upload video/admin (`media-service:5006`) (MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); MyRecipesPage gọi uploadApi.uploadImage(file, 'recipes') qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Gateway chuyển `/api/upload` về `backend-cluster:5000` trả URL hợp lệ được `getSafeMediaUrl` chấp nhận (`/uploads/...` hoặc HTTPS), trong khi video dùng `/api/media/upload-ticket` qua `media-cluster:5006`; cả hai hiển thị chính xác trên `RecipeDetailPage`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 11. E2E-RECIPE-0011 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0011 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe (Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức |
| 8 | **Kết quả mong đợi** | Danh sách `/recipes` và chi tiết `/recipes/{id}` phản ánh dữ liệu mới 100% ngay ở mili-giây tiếp theo, không bị kẹt dữ liệu cũ từ Redis. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 12. E2E-RECIPE-0012 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0012 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe (Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Danh sách `/recipes` và chi tiết `/recipes/{id}` phản ánh dữ liệu mới 100% ngay ở mili-giây tiếp theo, không bị kẹt dữ liệu cũ từ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 13. E2E-RECIPE-0013 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0013 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe (Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Danh sách `/recipes` và chi tiết `/recipes/{id}` phản ánh dữ liệu mới 100% ngay ở mili-giây tiếp theo, không bị kẹt dữ liệu cũ từ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 14. E2E-RECIPE-0014 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0014 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe (Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Danh sách `/recipes` và chi tiết `/recipes/{id}` phản ánh dữ liệu mới 100% ngay ở mili-giây tiếp theo, không bị kẹt dữ liệu cũ từ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 15. E2E-RECIPE-0015 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0015 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe [E2E-RECIPE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Tự động xóa Cache Redis (`RedisCatalogCache`) ngay sau khi Tạo / Sửa / Xóa Recipe (Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Làm ấm cache GET /api/recipes -> Tạo/Sửa/Xóa bài viết -> Gọi lại GET /api/recipes ngay lập tức |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Danh sách `/recipes` và chi tiết `/recipes/{id}` phản ánh dữ liệu mới 100% ngay ở mili-giây tiếp theo, không bị kẹt dữ liệu cũ từ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 16. E2E-RECIPE-0016 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0016 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn (CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service` |
| 8 | **Kết quả mong đợi** | Tất cả Member Active nhận thông báo `CHEF'S SELECTION` trong `NotificationDropdown` (qua SignalR `/hub/notifications` + REST summary) kèm link dẫn tới `/recipes/{newId}`; Member đã hết hạn không nhận thông báo VIP. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 17. E2E-RECIPE-0017 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0017 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn (CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Tất cả Member Active nhận thông báo `CHEF'S SELECTION` trong `NotificationDropdown` (qua SignalR `/hub/notifications` + REST summary) kèm link dẫn tới `/recipes/{newId}`; Member đã hết hạn không nhận thông báo VIP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 18. E2E-RECIPE-0018 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0018 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn (CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Tất cả Member Active nhận thông báo `CHEF'S SELECTION` trong `NotificationDropdown` (qua SignalR `/hub/notifications` + REST summary) kèm link dẫn tới `/recipes/{newId}`; Member đã hết hạn không nhận thông báo VIP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 19. E2E-RECIPE-0019 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0019 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn (CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Tất cả Member Active nhận thông báo `CHEF'S SELECTION` trong `NotificationDropdown` (qua SignalR `/hub/notifications` + REST summary) kèm link dẫn tới `/recipes/{newId}`; Member đã hết hạn không nhận thông báo VIP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 20. E2E-RECIPE-0020 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0020 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn [E2E-RECIPE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Chef hoặc Admin xuất bản Recipe mới kích hoạt sự kiện `recipe.published` gửi thông báo VIP tới tất cả Member đang còn hạn (CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); CHEF/ADMIN đăng công thức mới -> Catalog Outbox phát `recipe.published` -> `notification-service` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Tất cả Member Active nhận thông báo `CHEF'S SELECTION` trong `NotificationDropdown` (qua SignalR `/hub/notifications` + REST summary) kèm link dẫn tới `/recipes/{newId}`; Member đã hết hạn không nhận thông báo VIP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 21. E2E-RECIPE-0021 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0021 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) (CHEF đăng công thức đặc biệt mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); CHEF đăng công thức đặc biệt mới |
| 8 | **Kết quả mong đợi** | Sự kiện fanout được tiêu thụ bởi `RabbitMqConsumerWorker` mà không gây lỗi hay trùng lặp thông báo người dùng. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 22. E2E-RECIPE-0022 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0022 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) (CHEF đăng công thức đặc biệt mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); CHEF đăng công thức đặc biệt mới |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`)': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Sự kiện fanout được tiêu thụ bởi `RabbitMqConsumerWorker` mà không gây lỗi hay trùng lặp thông báo người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 23. E2E-RECIPE-0023 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0023 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) (CHEF đăng công thức đặc biệt mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); CHEF đăng công thức đặc biệt mới |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`)': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Sự kiện fanout được tiêu thụ bởi `RabbitMqConsumerWorker` mà không gây lỗi hay trùng lặp thông báo người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 24. E2E-RECIPE-0024 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0024 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) (CHEF đăng công thức đặc biệt mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); CHEF đăng công thức đặc biệt mới |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`)': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Sự kiện fanout được tiêu thụ bởi `RabbitMqConsumerWorker` mà không gây lỗi hay trùng lặp thông báo người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 25. E2E-RECIPE-0025 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0025 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) [E2E-RECIPE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Chef xuất bản Recipe đồng thời kích hoạt kênh Fanout Audit (`ChefRecipePubSubExchange` -> `ChefAuditQueue` trên `backend`) (CHEF đăng công thức đặc biệt mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); CHEF đăng công thức đặc biệt mới |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Sự kiện fanout được tiêu thụ bởi `RabbitMqConsumerWorker` mà không gây lỗi hay trùng lặp thông báo người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 26. E2E-RECIPE-0026 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0026 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef (Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway |
| 8 | **Kết quả mong đợi** | `catalog-service` từ chối HTTP 403 Forbidden; dữ liệu của Member B trong `CatalogDbContext` giữ nguyên vẹn. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 27. E2E-RECIPE-0027 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0027 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef (Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên luồng 'Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: `catalog-service` từ chối HTTP 403 Forbidden; dữ liệu của Member B trong `CatalogDbContext` giữ nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 28. E2E-RECIPE-0028 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0028 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef (Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: `catalog-service` từ chối HTTP 403 Forbidden; dữ liệu của Member B trong `CatalogDbContext` giữ nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 29. E2E-RECIPE-0029 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0029 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef (Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: `catalog-service` từ chối HTTP 403 Forbidden; dữ liệu của Member B trong `CatalogDbContext` giữ nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 30. E2E-RECIPE-0030 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0030 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef [E2E-RECIPE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Kiểm soát quyền sở hữu (Ownership & Anti-IDOR): Member A không thể Sửa (`PUT`) hoặc Xóa (`DELETE`) công thức của Member B hay của Chef (Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Member A gửi PUT/DELETE `/api/recipes/{recipeOfMemberB}` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: `catalog-service` từ chối HTTP 403 Forbidden; dữ liệu của Member B trong `CatalogDbContext` giữ nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 31. E2E-RECIPE-0031 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0031 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` (ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}` |
| 8 | **Kết quả mong đợi** | Cập nhật/xóa thành công trên `catalog-service`, xóa cache Redis và đồng bộ số đếm trên Admin Overview. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 32. E2E-RECIPE-0032 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0032 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` (ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Cập nhật/xóa thành công trên `catalog-service`, xóa cache Redis và đồng bộ số đếm trên Admin Overview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 33. E2E-RECIPE-0033 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0033 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` (ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Cập nhật/xóa thành công trên `catalog-service`, xóa cache Redis và đồng bộ số đếm trên Admin Overview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 34. E2E-RECIPE-0034 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0034 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` (ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Cập nhật/xóa thành công trên `catalog-service`, xóa cache Redis và đồng bộ số đếm trên Admin Overview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 35. E2E-RECIPE-0035 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0035 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` [E2E-RECIPE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Quyền tối cao của ADMIN: Admin sửa hoặc xóa được công thức bất kỳ từ `/admin?tab=recipes` (ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); ADMIN gọi PUT/DELETE `/api/recipes/{memberRecipeId}` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Cập nhật/xóa thành công trên `catalog-service`, xóa cache Redis và đồng bộ số đếm trên Admin Overview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 36. E2E-RECIPE-0036 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0036 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại (Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | `cloudinary.VerifyUpload` trả `false` -> `MediaController` trả 400 `'Upload response could not be verified.'`, không lưu `SecureUrl`, không phát `media.uploaded`. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 37. E2E-RECIPE-0037 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0037 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại (Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: `cloudinary.VerifyUpload` trả `false` -> `MediaController` trả 400 `'Upload response could not be verified.'`, không lưu `SecureUrl`, không phát `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 38. E2E-RECIPE-0038 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0038 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại (Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: `cloudinary.VerifyUpload` trả `false` -> `MediaController` trả 400 `'Upload response could not be verified.'`, không lưu `SecureUrl`, không phát `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 39. E2E-RECIPE-0039 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0039 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại (Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: `cloudinary.VerifyUpload` trả `false` -> `MediaController` trả 400 `'Upload response could not be verified.'`, không lưu `SecureUrl`, không phát `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 40. E2E-RECIPE-0040 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0040 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại [E2E-RECIPE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Bảo mật chữ ký Cloudinary trên `CompleteUpload`: Từ chối chữ ký giả mạo (`400 Bad Request`) không cho chèn URL độc hại (Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Sửa `signature` hoặc `publicId` khi gọi `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: `cloudinary.VerifyUpload` trả `false` -> `MediaController` trả 400 `'Upload response could not be verified.'`, không lưu `SecureUrl`, không phát `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 41. E2E-RECIPE-0041 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0041 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo (Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete` |
| 8 | **Kết quả mong đợi** | Truy vấn `item.TicketId == ticketId && item.UserId == userId` không khớp -> trả `404 Not Found` (`'Upload ticket was not found.'`). Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 42. E2E-RECIPE-0042 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0042 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo (Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Truy vấn `item.TicketId == ticketId && item.UserId == userId` không khớp -> trả `404 Not Found` (`'Upload ticket was not found.'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 43. E2E-RECIPE-0043 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0043 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo (Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Truy vấn `item.TicketId == ticketId && item.UserId == userId` không khớp -> trả `404 Not Found` (`'Upload ticket was not found.'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 44. E2E-RECIPE-0044 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0044 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo (Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Truy vấn `item.TicketId == ticketId && item.UserId == userId` không khớp -> trả `404 Not Found` (`'Upload ticket was not found.'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 45. E2E-RECIPE-0045 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0045 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo [E2E-RECIPE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Chặn IDOR trên Upload Ticket: Member B không thể hoàn tất (`complete`) ticket upload do Member A tạo (Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Member A tạo `ticketId` -> Member B gọi `POST /api/media/upload-ticket/{ticketId}/complete` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Truy vấn `item.TicketId == ticketId && item.UserId == userId` không khớp -> trả `404 Not Found` (`'Upload ticket was not found.'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 46. E2E-RECIPE-0046 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0046 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` (Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete` |
| 8 | **Kết quả mong đợi** | `MediaController` trả HTTP `410 Gone` với thông điệp `'Upload ticket has expired.'`. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 47. E2E-RECIPE-0047 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0047 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` (Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: `MediaController` trả HTTP `410 Gone` với thông điệp `'Upload ticket has expired.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 48. E2E-RECIPE-0048 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0048 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` (Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: `MediaController` trả HTTP `410 Gone` với thông điệp `'Upload ticket has expired.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 49. E2E-RECIPE-0049 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0049 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` (Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: `MediaController` trả HTTP `410 Gone` với thông điệp `'Upload ticket has expired.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 50. E2E-RECIPE-0050 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0050 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` [E2E-RECIPE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Hết hạn Upload Ticket sau 15 phút trả mã `410 Gone` (Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Ticket có `ExpiresAtUtc < DateTime.UtcNow` -> gọi `/complete` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: `MediaController` trả HTTP `410 Gone` với thông điệp `'Upload ticket has expired.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 51. E2E-RECIPE-0051 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0051 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox (Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần |
| 8 | **Kết quả mong đợi** | Lần 2 trả `200 OK` (`'Upload already completed.'`) với cùng `secureUrl`; bảng `MediaOutboxMessages` chỉ có ĐÚNG 1 sự kiện `media.uploaded`. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 52. E2E-RECIPE-0052 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0052 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox (Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Lần 2 trả `200 OK` (`'Upload already completed.'`) với cùng `secureUrl`; bảng `MediaOutboxMessages` chỉ có ĐÚNG 1 sự kiện `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 53. E2E-RECIPE-0053 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0053 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox (Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Lần 2 trả `200 OK` (`'Upload already completed.'`) với cùng `secureUrl`; bảng `MediaOutboxMessages` chỉ có ĐÚNG 1 sự kiện `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 54. E2E-RECIPE-0054 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0054 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox (Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Lần 2 trả `200 OK` (`'Upload already completed.'`) với cùng `secureUrl`; bảng `MediaOutboxMessages` chỉ có ĐÚNG 1 sự kiện `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 55. E2E-RECIPE-0055 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0055 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox [E2E-RECIPE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Tính lũy đẳng (Idempotency) của `CompleteUpload`: Gọi `/complete` lần 2 với cùng chữ ký hợp lệ trả `200 OK` mà không nhân đôi Outbox (Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Replay `POST /api/media/upload-ticket/{id}/complete` 2 lần |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Lần 2 trả `200 OK` (`'Upload already completed.'`) với cùng `secureUrl`; bảng `MediaOutboxMessages` chỉ có ĐÚNG 1 sự kiện `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 56. E2E-RECIPE-0056 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0056 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới (Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới |
| 8 | **Kết quả mong đợi** | Ticket rác quá 24h bị `ExecuteDeleteAsync` dọn sạch mà không ảnh hưởng các ticket đang hoạt động. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 57. E2E-RECIPE-0057 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0057 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới (Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Ticket rác quá 24h bị `ExecuteDeleteAsync` dọn sạch mà không ảnh hưởng các ticket đang hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 58. E2E-RECIPE-0058 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0058 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới (Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Ticket rác quá 24h bị `ExecuteDeleteAsync` dọn sạch mà không ảnh hưởng các ticket đang hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 59. E2E-RECIPE-0059 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0059 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới (Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Ticket rác quá 24h bị `ExecuteDeleteAsync` dọn sạch mà không ảnh hưởng các ticket đang hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 60. E2E-RECIPE-0060 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0060 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới [E2E-RECIPE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Tự động dọn dẹp ticket rác quá hạn trên 24 giờ (`ExpiresAtUtc < now.AddDays(-1)`) khi cấp ticket mới (Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Seed ticket cũ hết hạn > 24h trong `MediaDbContext` -> tạo ticket mới |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Ticket rác quá 24h bị `ExecuteDeleteAsync` dọn sạch mà không ảnh hưởng các ticket đang hoạt động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 61. E2E-RECIPE-0061 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0061 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng (Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI |
| 8 | **Kết quả mong đợi** | Trả 503 `'Media uploads are not configured.'`; UI hiển thị lỗi rõ ràng, cho phép người dùng dán URL YouTube/Vimeo HTTPS thay thế. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 62. E2E-RECIPE-0062 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0062 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng (Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI |
| 8 | **Kết quả mong đợi** | Trên luồng 'Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Trả 503 `'Media uploads are not configured.'`; UI hiển thị lỗi rõ ràng, cho phép người dùng dán URL YouTube/Vimeo HTTPS thay thế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 63. E2E-RECIPE-0063 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0063 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng (Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Trả 503 `'Media uploads are not configured.'`; UI hiển thị lỗi rõ ràng, cho phép người dùng dán URL YouTube/Vimeo HTTPS thay thế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 64. E2E-RECIPE-0064 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0064 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng (Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Trả 503 `'Media uploads are not configured.'`; UI hiển thị lỗi rõ ràng, cho phép người dùng dán URL YouTube/Vimeo HTTPS thay thế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 65. E2E-RECIPE-0065 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0065 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng [E2E-RECIPE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Khi `media-service` chưa cấu hình Cloudinary (`!cloudinary.IsConfigured`) trả `503 Service Unavailable` rõ ràng (Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Thiếu `Cloudinary__ApiKey` -> bấm upload trên UI |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Trả 503 `'Media uploads are not configured.'`; UI hiển thị lỗi rõ ràng, cho phép người dùng dán URL YouTube/Vimeo HTTPS thay thế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 66. E2E-RECIPE-0066 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0066 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket (Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket` |
| 8 | **Kết quả mong đợi** | Guest nhận 401; 3 vai trò sáng tạo nội dung nhận 200 kèm `ticketId`, `uploadUrl` và `fields` ký sẵn. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 67. E2E-RECIPE-0067 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0067 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket (Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Guest nhận 401; 3 vai trò sáng tạo nội dung nhận 200 kèm `ticketId`, `uploadUrl` và `fields` ký sẵn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 68. E2E-RECIPE-0068 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0068 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket (Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Guest nhận 401; 3 vai trò sáng tạo nội dung nhận 200 kèm `ticketId`, `uploadUrl` và `fields` ký sẵn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 69. E2E-RECIPE-0069 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0069 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket (Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Guest nhận 401; 3 vai trò sáng tạo nội dung nhận 200 kèm `ticketId`, `uploadUrl` và `fields` ký sẵn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 70. E2E-RECIPE-0070 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0070 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket [E2E-RECIPE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Phân quyền `MediaController` (`[Authorize(Roles = ContentCreators)]`): Guest bị chặn `401`, nhưng `MEMBER`, `CHEF`, `ADMIN` đều được cấp ticket (Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Guest vs MEMBER/CHEF/ADMIN gọi `POST /api/media/upload-ticket` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Guest nhận 401; 3 vai trò sáng tạo nội dung nhận 200 kèm `ticketId`, `uploadUrl` và `fields` ký sẵn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 71. E2E-RECIPE-0071 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0071 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` (contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ') qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Lưu thành công; lọc Format = VIDEO trên `/recipes` thấy ngay bài viết; mở trang chi tiết phát đúng iframe embed HTTPS. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 72. E2E-RECIPE-0072 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0072 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` (contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ') qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Lưu thành công; lọc Format = VIDEO trên `/recipes` thấy ngay bài viết; mở trang chi tiết phát đúng iframe embed HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 73. E2E-RECIPE-0073 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0073 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` (contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ') qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Lưu thành công; lọc Format = VIDEO trên `/recipes` thấy ngay bài viết; mở trang chi tiết phát đúng iframe embed HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 74. E2E-RECIPE-0074 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0074 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` (contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ') qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Lưu thành công; lọc Format = VIDEO trên `/recipes` thấy ngay bài viết; mở trang chi tiết phát đúng iframe embed HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 75. E2E-RECIPE-0075 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0075 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` [E2E-RECIPE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Tạo công thức định dạng `VIDEO` / `TALKSHOW` / `LIVESHOW` kèm YouTube/Vimeo HTTPS và lọc đúng trên `/recipes` (contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ') qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); contentType='VIDEO', videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Lưu thành công; lọc Format = VIDEO trên `/recipes` thấy ngay bài viết; mở trang chi tiết phát đúng iframe embed HTTPS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 76. E2E-RECIPE-0076 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0076 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation (Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'` |
| 8 | **Kết quả mong đợi** | UI chặn ngay tại form; nếu gửi thẳng qua API Gateway thì `SafeUrlAttribute` / validation backend từ chối 400. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 77. E2E-RECIPE-0077 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0077 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation (Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: UI chặn ngay tại form; nếu gửi thẳng qua API Gateway thì `SafeUrlAttribute` / validation backend từ chối 400. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 78. E2E-RECIPE-0078 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0078 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation (Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: UI chặn ngay tại form; nếu gửi thẳng qua API Gateway thì `SafeUrlAttribute` / validation backend từ chối 400. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 79. E2E-RECIPE-0079 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0079 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation (Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: UI chặn ngay tại form; nếu gửi thẳng qua API Gateway thì `SafeUrlAttribute` / validation backend từ chối 400. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 80. E2E-RECIPE-0080 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0080 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation [E2E-RECIPE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Chặn lưu URL ảnh/video độc hại (`javascript:`, `http://`, `data:`) xuyên từ `RecipeVideoField`/`safeUrl.js` tới backend validation (Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Cố gửi `videoUrl='javascript:alert(1)'` hoặc `imageUrl='http://evil.local/a.jpg'` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: UI chặn ngay tại form; nếu gửi thẳng qua API Gateway thì `SafeUrlAttribute` / validation backend từ chối 400. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 81. E2E-RECIPE-0081 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0081 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest (Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest |
| 8 | **Kết quả mong đợi** | Bài Free hiển thị toàn văn; bài Paid tự động áp dụng rào chắn 30% PREVIEW + khóa video cho Guest. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 82. E2E-RECIPE-0082 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0082 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest (Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest |
| 8 | **Kết quả mong đợi** | Trên luồng 'Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Bài Free hiển thị toàn văn; bài Paid tự động áp dụng rào chắn 30% PREVIEW + khóa video cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 83. E2E-RECIPE-0083 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0083 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest (Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Bài Free hiển thị toàn văn; bài Paid tự động áp dụng rào chắn 30% PREVIEW + khóa video cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 84. E2E-RECIPE-0084 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0084 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest (Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Bài Free hiển thị toàn văn; bài Paid tự động áp dụng rào chắn 30% PREVIEW + khóa video cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 85. E2E-RECIPE-0085 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0085 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest [E2E-RECIPE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Tạo công thức với quyền `IsFree=false` (Members Only) vs `IsFree=true` (Complimentary) và kiểm chứng ngay bằng trình duyệt Guest (Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Tạo 1 bài Free và 1 bài Paid -> mở bằng cửa sổ ẩn danh Guest |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Bài Free hiển thị toàn văn; bài Paid tự động áp dụng rào chắn 30% PREVIEW + khóa video cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 86. E2E-RECIPE-0086 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0086 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` (Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới |
| 8 | **Kết quả mong đợi** | Tất cả các màn hình danh sách, studio cá nhân và trang chi tiết đồng bộ tức thì; Guest chuyển sang chỉ thấy 30% nguyên liệu mới. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 87. E2E-RECIPE-0087 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0087 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` (Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới |
| 8 | **Kết quả mong đợi** | Trên luồng 'Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Tất cả các màn hình danh sách, studio cá nhân và trang chi tiết đồng bộ tức thì; Guest chuyển sang chỉ thấy 30% nguyên liệu mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 88. E2E-RECIPE-0088 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0088 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` (Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Tất cả các màn hình danh sách, studio cá nhân và trang chi tiết đồng bộ tức thì; Guest chuyển sang chỉ thấy 30% nguyên liệu mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 89. E2E-RECIPE-0089 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0089 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` (Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Tất cả các màn hình danh sách, studio cá nhân và trang chi tiết đồng bộ tức thì; Guest chuyển sang chỉ thấy 30% nguyên liệu mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 90. E2E-RECIPE-0090 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0090 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` [E2E-RECIPE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Sửa tiêu đề, danh mục, nguyên liệu và trạng thái Free/Paid của Recipe (`PUT /api/recipes/{id}`) phản ánh xuyên suốt `/my-recipes`, `/recipes` và `/recipes/{id}` (Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Đổi bài từ Free sang Paid và thêm 4 nguyên liệu mới |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Tất cả các màn hình danh sách, studio cá nhân và trang chi tiết đồng bộ tức thì; Guest chuyển sang chỉ thấy 30% nguyên liệu mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 91. E2E-RECIPE-0091 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0091 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ (Xóa bài 599 -> mở `/recipes/599`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Xóa bài 599 -> mở `/recipes/599` |
| 8 | **Kết quả mong đợi** | Bài biến mất khỏi `/recipes` và `/my-recipes`; truy cập `/recipes/599` hiện `RecipeDetailErrorState` an toàn. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 92. E2E-RECIPE-0092 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0092 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ (Xóa bài 599 -> mở `/recipes/599`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Xóa bài 599 -> mở `/recipes/599` |
| 8 | **Kết quả mong đợi** | Trên luồng 'Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Bài biến mất khỏi `/recipes` và `/my-recipes`; truy cập `/recipes/599` hiện `RecipeDetailErrorState` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 93. E2E-RECIPE-0093 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0093 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ (Xóa bài 599 -> mở `/recipes/599`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Xóa bài 599 -> mở `/recipes/599` |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Bài biến mất khỏi `/recipes` và `/my-recipes`; truy cập `/recipes/599` hiện `RecipeDetailErrorState` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 94. E2E-RECIPE-0094 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0094 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ (Xóa bài 599 -> mở `/recipes/599`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Xóa bài 599 -> mở `/recipes/599` |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Bài biến mất khỏi `/recipes` và `/my-recipes`; truy cập `/recipes/599` hiện `RecipeDetailErrorState` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 95. E2E-RECIPE-0095 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0095 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ [E2E-RECIPE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Xóa Recipe (`DELETE /api/recipes/{id}`) gỡ sạch khỏi danh mục và trả 404/ErrorState khi truy cập lại URL cũ (Xóa bài 599 -> mở `/recipes/599`) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Xóa bài 599 -> mở `/recipes/599` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Bài biến mất khỏi `/recipes` và `/my-recipes`; truy cập `/recipes/599` hiện `RecipeDetailErrorState` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 96. E2E-RECIPE-0096 — Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0096 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)': Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace).<br>2. Thực hiện kịch bản: Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo (Payload chứa thẻ HTML/script trong mọi trường văn bản) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI Studio -> Media/Catalog -> Redis -> Outbox)' (Chromium 1280x800; full MediaDb + CatalogDb + NotificationDb trace); Payload chứa thẻ HTML/script trong mọi trường văn bản |
| 8 | **Kết quả mong đợi** | Lưu và truyền qua JSON/RabbitMQ không gãy định dạng; khi render trên `/recipes`, `/recipes/{id}`, `/admin` và `NotificationDropdown` đều là văn bản thuần không thực thi mã. Trạng thái trên MediaDb, CatalogDb, Redis cache và hộp thư thông báo người đọc đồng bộ xuyên suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 97. E2E-RECIPE-0097 — Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0097 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)': Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check).<br>2. Thực hiện kịch bản: Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo (Payload chứa thẻ HTML/script trong mọi trường văn bản) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rào chắn Ủy quyền, Quyền Sở hữu & Chữ ký Upload (Anti-IDOR)' (Cross-user token / anonymous boundary / signature verification check); Payload chứa thẻ HTML/script trong mọi trường văn bản |
| 8 | **Kết quả mong đợi** | Trên luồng 'Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo': hệ thống thực thi đúng ranh giới chủ sở hữu và chữ ký HMAC Cloudinary (chặn 401/403/404 mọi truy cập trái phép hoặc ticket người khác), đồng thời đảm bảo: Lưu và truyền qua JSON/RabbitMQ không gãy định dạng; khi render trên `/recipes`, `/recipes/{id}`, `/admin` và `NotificationDropdown` đều là văn bản thuần không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 98. E2E-RECIPE-0098 — Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0098 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)': Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume).<br>2. Thực hiện kịch bản: Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo (Payload chứa thẻ HTML/script trong mọi trường văn bản) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (Redis Cold / RabbitMQ Tạm hoãn Outbox 10s)' (FLUSHDB Redis + 10s broker pause/resume); Payload chứa thẻ HTML/script trong mọi trường văn bản |
| 8 | **Kết quả mong đợi** | Khi Redis lạnh hoặc RabbitMQ trễ 10s trong lúc chạy 'Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo': API chính vẫn phản hồi ổn định, dữ liệu SQL không hỏng và Outbox tự phát bù hoàn tất: Lưu và truyền qua JSON/RabbitMQ không gãy định dạng; khi render trên `/recipes`, `/recipes/{id}`, `/admin` và `NotificationDropdown` đều là văn bản thuần không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 99. E2E-RECIPE-0099 — Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0099 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)': Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay).<br>2. Thực hiện kịch bản: Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo (Payload chứa thẻ HTML/script trong mọi trường văn bản) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Bấm đúp & Phát lại Sự kiện (Idempotency Guard)' (Double-click 500ms latency + Outbox/complete replay); Payload chứa thẻ HTML/script trong mọi trường văn bản |
| 8 | **Kết quả mong đợi** | Khi người dùng bấm đúp hoặc bản tin được giao lại trong kịch bản 'Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo': khóa UI kết hợp idempotency phía server ngăn tạo bài/sự kiện trùng lặp, giữ chuẩn kết quả: Lưu và truyền qua JSON/RabbitMQ không gãy định dạng; khi render trên `/recipes`, `/recipes/{id}`, `/admin` và `NotificationDropdown` đều là văn bản thuần không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |

### 100. E2E-RECIPE-0100 — Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-RECIPE-0100 |
| 3 | **Tên kiểm thử** | Hành trình Recipe & Media [Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS] — Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo [E2E-RECIPE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình xuất bản công thức & tải media ở nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS': Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization).<br>2. Thực hiện kịch bản: Chống XSS xuyên suốt hành trình: tác giả nhập `<script>alert('XSS')</script>` vào Tiêu đề / Nguyên liệu / Cách nấu -> hiển thị an toàn cho người đọc và thông báo (Payload chứa thẻ HTML/script trong mọi trường văn bản) qua UI -> Gateway -> Media/Catalog/Notification.<br>3. Đối chiếu SQL (MediaDb, CatalogDb, NotificationDb), Redis cache và giao diện người đọc. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Media WebP/MP4 & Lọc An toàn URL/XSS' (Viewport 360x800; UTF-8 Vietnamese + SafeUrl/XSS sanitization); Payload chứa thẻ HTML/script trong mọi trường văn bản |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu và media WebP/MP4: modal/trình phát hiển thị gọn không tràn ngang, chặn mọi URL độc hại và đạt kết quả: Lưu và truyền qua JSON/RabbitMQ không gãy định dạng; khi render trên `/recipes`, `/recipes/{id}`, `/admin` và `NotificationDropdown` đều là văn bản thuần không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: MyRecipesPage/AdminDashboardPage -> mediaUpload.js -> media-service:5006 -> Cloudinary stub -> catalog-service:5003 -> Redis invalidation -> RabbitMQ recipe.published -> notification-service. |
